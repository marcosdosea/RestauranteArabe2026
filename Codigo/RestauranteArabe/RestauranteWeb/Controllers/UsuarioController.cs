using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RestauranteWeb.Areas.Identity.Data;
using RestauranteWeb.Mappers;
using RestauranteWeb.Models;

namespace RestauranteWeb.Controllers;

[Authorize(Roles = "admin")]
public class UsuarioController : Controller
{
    private readonly UserManager<UsuarioIdentity> _userManager;
    private readonly Core.Service.IRestauranteService _restauranteService;

    public UsuarioController(UserManager<UsuarioIdentity> userManager, Core.Service.IRestauranteService restauranteService)
    {
        _userManager = userManager;
        _restauranteService = restauranteService;
    }

    public async Task<IActionResult> Index()
    {
        var usuarios = _userManager.Users.OrderBy(u => u.Email).ToList();
        var viewModels = new List<UsuarioViewModel>();
        foreach (var usuario in usuarios)
        {
            var perfil = (await _userManager.GetRolesAsync(usuario)).FirstOrDefault();
            var nomeRestaurante = usuario.IdRestaurante.HasValue
                ? _restauranteService.GetAll().FirstOrDefault(r => r.Id == usuario.IdRestaurante.Value)?.Nome
                : null;
            viewModels.Add(usuario.ToViewModel(perfil, nomeRestaurante));
        }
        return View(viewModels);
    }

    public async Task<IActionResult> Create()
    {
        CarregarListas();
        return View(new UsuarioViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(UsuarioViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            CarregarListas();
            return View(viewModel);
        }

        if (string.IsNullOrWhiteSpace(viewModel.Senha))
        {
            ModelState.AddModelError(nameof(viewModel.Senha), "Informe a senha.");
            CarregarListas();
            return View(viewModel);
        }

        var usuario = new UsuarioIdentity
        {
            UserName = viewModel.Email,
            Email = viewModel.Email,
            Nome = viewModel.Nome,
            IdRestaurante = viewModel.IdRestaurante
        };

        var result = await _userManager.CreateAsync(usuario, viewModel.Senha);
        if (result.Succeeded)
        {
            await _userManager.AddToRoleAsync(usuario, viewModel.Perfil);
            return RedirectToAction(nameof(Index));
        }

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }

        CarregarListas();
        return View(viewModel);
    }

    public async Task<IActionResult> Edit(string? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var usuario = await _userManager.FindByIdAsync(id);
        if (usuario is null)
        {
            return NotFound();
        }

        var perfil = (await _userManager.GetRolesAsync(usuario)).FirstOrDefault();
        var nomeRestaurante = usuario.IdRestaurante.HasValue
            ? _restauranteService.GetAll().FirstOrDefault(r => r.Id == usuario.IdRestaurante.Value)?.Nome
            : null;

        var viewModel = usuario.ToViewModel(perfil, nomeRestaurante);
        CarregarListas();
        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, UsuarioViewModel viewModel)
    {
        if (id != viewModel.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            CarregarListas();
            return View(viewModel);
        }

        var usuario = await _userManager.FindByIdAsync(id);
        if (usuario is null)
        {
            return NotFound();
        }

        // Proteção: admin não pode remover o próprio perfil admin
        var usuarioAtualId = _userManager.GetUserId(User);
        if (usuario.Id == usuarioAtualId && viewModel.Perfil != "admin")
        {
            ModelState.AddModelError(nameof(viewModel.Perfil), "Você não pode remover seu próprio perfil de administrador.");
            CarregarListas();
            return View(viewModel);
        }

        // Atualizar e-mail/UserName
        if (usuario.UserName != viewModel.Email)
        {
            await _userManager.SetUserNameAsync(usuario, viewModel.Email);
        }
        if (usuario.Email != viewModel.Email)
        {
            await _userManager.SetEmailAsync(usuario, viewModel.Email);
        }

        // Atualizar nome
        usuario.Nome = viewModel.Nome;

        // Atualizar restaurante
        usuario.IdRestaurante = viewModel.IdRestaurante;

        // Atualizar perfil se mudou
        var perfilAtual = (await _userManager.GetRolesAsync(usuario)).FirstOrDefault();
        if (perfilAtual != viewModel.Perfil)
        {
            if (!string.IsNullOrEmpty(perfilAtual))
            {
                await _userManager.RemoveFromRoleAsync(usuario, perfilAtual!);
            }
            await _userManager.AddToRoleAsync(usuario, viewModel.Perfil);
        }

        await _userManager.UpdateAsync(usuario);

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(string? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var usuario = await _userManager.FindByIdAsync(id);
        if (usuario is null)
        {
            return NotFound();
        }

        var perfil = (await _userManager.GetRolesAsync(usuario)).FirstOrDefault();
        var nomeRestaurante = usuario.IdRestaurante.HasValue
            ? _restauranteService.GetAll().FirstOrDefault(r => r.Id == usuario.IdRestaurante.Value)?.Nome
            : null;

        var viewModel = usuario.ToViewModel(perfil, nomeRestaurante);
        return View(viewModel);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string id)
    {
        var usuarioAtualId = _userManager.GetUserId(User);
        if (id == usuarioAtualId)
        {
            TempData["Error"] = "Você não pode excluir o seu próprio usuário.";
            return RedirectToAction(nameof(Index));
        }

        var usuario = await _userManager.FindByIdAsync(id);
        if (usuario is null)
        {
            return NotFound();
        }

        await _userManager.DeleteAsync(usuario);
        return RedirectToAction(nameof(Index));
    }

    private void CarregarListas()
    {
        ViewBag.Perfis = new SelectList(new[] { "admin", "user" });
        var restaurantes = _restauranteService.GetAll()
            .Select(r => new { Id = r.Id.ToString(), Nome = r.Nome })
            .Prepend(new { Id = "", Nome = "Sem restaurante" });
        ViewBag.Restaurantes = new SelectList(restaurantes, "Id", "Nome");
    }
}
