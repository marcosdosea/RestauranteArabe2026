using Core;
using Core.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RestauranteWeb.Helpers;
using RestauranteWeb.Mappers;
using RestauranteWeb.Models;

namespace RestauranteWeb.Controllers;

[Authorize]
public class MesaController : Controller
{
    private readonly IMesaService mesaService;
    private readonly IRestauranteService restauranteService;
    private readonly UsuarioAtual _usuarioAtual;

    public MesaController(
        IMesaService mesaService,
        IRestauranteService restauranteService,
        UsuarioAtual usuarioAtual)
    {
        this.mesaService = mesaService;
        this.restauranteService = restauranteService;
        this._usuarioAtual = usuarioAtual;
    }

    // GET: MesaController
    public ActionResult Index()
    {
        var mesas = mesaService.GetAll()
            .Where(x => _usuarioAtual.PodeAcessar(x.IdRestaurante))
            .Select(mesa => MesaMapper.ToViewModel(mesa));
        return View(mesas);
    }

    // GET: MesaController/Details/5
    public ActionResult Details(uint id)
    {
        var mesa = mesaService.Get(id);
        if (mesa == null || !_usuarioAtual.PodeAcessar(mesa.IdRestaurante))
            return NotFound();
        var mesaViewModel = MesaMapper.ToViewModel(mesa);
        return View(mesaViewModel);
    }

    // GET: MesaController/Create
    public ActionResult Create()
    {
        CarregarListas();
        return View(new MesaViewModel());
    }

    // POST: MesaController/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Create(MesaViewModel mesaViewModel)
    {
        if (!_usuarioAtual.PodeAcessar(mesaViewModel.IdRestaurante))
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            var mesa = MesaMapper.ToEntity(mesaViewModel);
            mesaService.Create(mesa);
        }
        return RedirectToAction(nameof(Index));
    }

    // GET: MesaController/Edit/5
    public ActionResult Edit(uint id)
    {
        var mesa = mesaService.Get(id);
        if (mesa == null || !_usuarioAtual.PodeAcessar(mesa.IdRestaurante))
            return NotFound();
        var mesaViewModel = MesaMapper.ToViewModel(mesa);
        CarregarListas();
        return View(mesaViewModel);
    }

    // POST: MesaController/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Edit(MesaViewModel mesaViewModel)
    {
        if (!_usuarioAtual.PodeAcessar(mesaViewModel.IdRestaurante))
        {
            return NotFound();
        }

        var existente = mesaService.Get(mesaViewModel.Id);
        if (existente is null || !_usuarioAtual.PodeAcessar(existente.IdRestaurante))
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            var mesa = MesaMapper.ToEntity(mesaViewModel);
            mesaService.Edit(mesa);
        }
        return RedirectToAction(nameof(Index));
    }

    // GET: MesaController/Delete/5
    public ActionResult Delete(uint id)
    {
        var mesa = mesaService.Get(id);
        if (mesa == null || !_usuarioAtual.PodeAcessar(mesa.IdRestaurante))
            return NotFound();
        var mesaViewModel = MesaMapper.ToViewModel(mesa);
        return View(mesaViewModel);
    }

    // POST: MesaController/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Delete(MesaViewModel mesaViewModel)
    {
        var mesa = mesaService.Get(mesaViewModel.Id);
        if (mesa is null || !_usuarioAtual.PodeAcessar(mesa.IdRestaurante))
        {
            return NotFound();
        }

        mesaService.Delete(mesaViewModel.Id);
        return RedirectToAction(nameof(Index));
    }

    private void CarregarListas()
    {
        ViewBag.Restaurantes = new SelectList(restauranteService.GetAll()
            .Where(r => _usuarioAtual.PodeAcessar(r.Id)), nameof(Restaurante.Id), nameof(Restaurante.Nome));
    }
}
