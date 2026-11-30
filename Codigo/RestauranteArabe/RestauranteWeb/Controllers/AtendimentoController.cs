using Core.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RestauranteWeb.Mappers;
using RestauranteWeb.Models;

namespace RestauranteWeb.Controllers;

public class AtendimentoController : Controller
{
    private readonly IAtendimentoService _service;

    public AtendimentoController(IAtendimentoService service)
    {
        _service = service;
    }

    public IActionResult Index()
    {
        var atendimentos = _service.GetAll().Select(atendimento => atendimento.ToViewModel());
        return View(atendimentos);
    }

    public IActionResult Details(uint? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var atendimento = _service.Get(id.Value);
        return atendimento is null ? NotFound() : View(atendimento.ToViewModel());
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
        if (atendimento is null)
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

        if (_service.Get(id) is null)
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
        return atendimento is null ? NotFound() : View(atendimento.ToViewModel());
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(uint id)
    {
        if (_service.Get(id) is null)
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

    private void CarregarListas(uint idAtendimento = 0)
    {
        var mesas = _service.GetMesasDisponiveis(idAtendimento)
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
