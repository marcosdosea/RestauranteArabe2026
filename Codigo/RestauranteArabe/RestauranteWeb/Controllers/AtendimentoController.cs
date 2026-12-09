using Core.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RestauranteWeb.Helpers;
using RestauranteWeb.Mappers;
using RestauranteWeb.Models;

namespace RestauranteWeb.Controllers;

[Authorize]
public class AtendimentoController : Controller
{
    private readonly IAtendimentoService _service;
    private readonly IMesaService _mesaService;
    private readonly IPagamentoService _pagamentoService;
    private readonly UsuarioAtual _usuarioAtual;

    public AtendimentoController(IAtendimentoService service, IMesaService mesaService, IPagamentoService pagamentoService, UsuarioAtual usuarioAtual)
    {
        _service = service;
        _mesaService = mesaService;
        _pagamentoService = pagamentoService;
        _usuarioAtual = usuarioAtual;
    }

    public IActionResult Index()
    {
        var atendimentos = _service.GetAll()
            .Where(atendimento => _usuarioAtual.PodeAcessar(atendimento.IdMesaNavigation.IdRestaurante))
            .Select(atendimento => atendimento.ToViewModel());
        return View(atendimentos);
    }

    public IActionResult Details(uint? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var atendimento = _service.Get(id.Value);
        if (atendimento is null || !_usuarioAtual.PodeAcessar(atendimento.IdMesaNavigation.IdRestaurante))
        {
            return NotFound();
        }
        return View(atendimento.ToViewModel());
    }

    public IActionResult Create()
    {
        CarregarListas();
        return View(new AtendimentoViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(AtendimentoViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            CarregarListas();
            return View(viewModel);
        }

        var mesa = _mesaService.Get(viewModel.IdMesa);
        if (mesa is null || !_usuarioAtual.PodeAcessar(mesa.IdRestaurante))
        {
            return NotFound();
        }

        try
        {
            var id = _service.Create(viewModel.ToEntity());
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(nameof(viewModel.IdMesa), ex.Message);
            CarregarListas();
            return View(viewModel);
        }
    }

    public IActionResult Edit(uint? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var atendimento = _service.Get(id.Value);
        if (atendimento is null || !_usuarioAtual.PodeAcessar(atendimento.IdMesaNavigation.IdRestaurante))
        {
            return NotFound();
        }

        CarregarListas(atendimento.Id);
        return View(atendimento.ToViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(uint id, AtendimentoViewModel viewModel)
    {
        if (id != viewModel.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            CarregarListas(id);
            return View(viewModel);
        }

        var existente = _service.Get(id);
        if (existente is null || !_usuarioAtual.PodeAcessar(existente.IdMesaNavigation.IdRestaurante))
        {
            return NotFound();
        }

        var mesa = _mesaService.Get(viewModel.IdMesa);
        if (mesa is null || !_usuarioAtual.PodeAcessar(mesa.IdRestaurante))
        {
            return NotFound();
        }

        try
        {
            _service.Edit(viewModel.ToEntity());
            return RedirectToAction(nameof(Index));
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(nameof(viewModel.IdMesa), ex.Message);
            CarregarListas(id);
            return View(viewModel);
        }
    }

    public IActionResult Delete(uint? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var atendimento = _service.Get(id.Value);
        if (atendimento is null || !_usuarioAtual.PodeAcessar(atendimento.IdMesaNavigation.IdRestaurante))
        {
            return NotFound();
        }
        return View(atendimento.ToViewModel());
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(uint id)
    {
        var atendimento = _service.Get(id);
        if (atendimento is null || !_usuarioAtual.PodeAcessar(atendimento.IdMesaNavigation.IdRestaurante))
        {
            return NotFound();
        }

        try
        {
            _service.Delete(id);
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = "Este atendimento já possui pedidos ou pagamentos e não pode ser excluído.";
            return RedirectToAction(nameof(Index));
        }
    }

    public IActionResult Finalizar(uint? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var atendimento = _service.Get(id.Value);
        if (atendimento is null || !_usuarioAtual.PodeAcessar(atendimento.IdMesaNavigation.IdRestaurante))
        {
            return NotFound();
        }

        if (atendimento.Status != "I")
        {
            TempData["Error"] = "Somente atendimentos em andamento podem ser finalizados.";
            return RedirectToAction(nameof(Details), new { id });
        }

        var viewModel = atendimento.ToViewModel();
        viewModel.TotalPago = _pagamentoService.GetTotalPago(atendimento.Id);
        return View(viewModel);
    }

    [HttpPost, ActionName("Finalizar")]
    [ValidateAntiForgeryToken]
    public IActionResult FinalizarConfirmed(uint id)
    {
        var atendimento = _service.Get(id);
        if (atendimento is null || !_usuarioAtual.PodeAcessar(atendimento.IdMesaNavigation.IdRestaurante))
        {
            return NotFound();
        }

        try
        {
            _service.Finalizar(id);
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (ArgumentException ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(Details), new { id });
        }
    }

    private void CarregarListas(uint idAtendimento = 0)
    {
        var mesas = _service.GetMesasDisponiveis(idAtendimento)
            .Where(mesa => _usuarioAtual.PodeAcessar(mesa.IdRestaurante))
            .Select(mesa => new
            {
                mesa.Id,
                Descricao = $"{mesa.Identificacao} - {mesa.IdRestauranteNavigation.Nome}"
            });

        ViewBag.Mesas = new SelectList(mesas, "Id", "Descricao");
        ViewBag.Status = new SelectList(new[]
        {
            new { Valor = "I", Descricao = "Iniciado" },
            new { Valor = "C", Descricao = "Cancelado" }
        }, "Valor", "Descricao");
    }
}
