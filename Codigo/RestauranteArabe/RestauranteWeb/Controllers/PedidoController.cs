using System.Globalization;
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
public class PedidoController : Controller
{
    private readonly IPedidoService _service;
    private readonly IAtendimentoService _atendimentoService;
    private readonly IFuncionarioService _funcionarioService;
    private readonly IItemCardapioService _itemCardapioService;
    private readonly UsuarioAtual _usuarioAtual;

    public PedidoController(
        IPedidoService service,
        IAtendimentoService atendimentoService,
        IFuncionarioService funcionarioService,
        IItemCardapioService itemCardapioService,
        UsuarioAtual usuarioAtual)
    {
        _service = service;
        _atendimentoService = atendimentoService;
        _funcionarioService = funcionarioService;
        _itemCardapioService = itemCardapioService;
        _usuarioAtual = usuarioAtual;
    }

    public IActionResult Index(uint? idAtendimento)
    {
        var pedidos = idAtendimento is null
            ? _service.GetAll()
            : _service.GetByAtendimento(idAtendimento.Value);

        pedidos = pedidos.Where(pedido => _usuarioAtual.PodeAcessar(pedido.IdAtendimentoNavigation.IdMesaNavigation.IdRestaurante));

        ViewBag.IdAtendimento = idAtendimento;
        return View(pedidos.Select(pedido => pedido.ToViewModel()));
    }

    public IActionResult Details(uint? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var pedido = _service.Get(id.Value);
        return pedido is null || !_usuarioAtual.PodeAcessar(pedido.IdAtendimentoNavigation.IdMesaNavigation.IdRestaurante) ? NotFound() : View(pedido.ToViewModel());
    }

    public IActionResult Create(uint? idAtendimento)
    {
        var viewModel = new PedidoViewModel();

        if (idAtendimento is null)
        {
            CarregarAtendimentos();
            return View(viewModel);
        }

        var atendimento = _atendimentoService.Get(idAtendimento.Value);
        if (atendimento is null || !_usuarioAtual.PodeAcessar(atendimento.IdMesaNavigation.IdRestaurante))
        {
            return NotFound();
        }

        if (!_service.AtendimentoPodeReceberPedidos(idAtendimento.Value))
        {
            TempData["Error"] = "Só é possível registrar pedidos em um atendimento em andamento.";
            return RedirectToAction(nameof(Index));
        }

        viewModel.IdAtendimento = idAtendimento.Value;
        viewModel.Itens.Add(new PedidoItemViewModel());
        CarregarListas(viewModel);
        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(PedidoViewModel viewModel)
    {
        var atendimento = _atendimentoService.Get(viewModel.IdAtendimento);
        if (atendimento is null || !_usuarioAtual.PodeAcessar(atendimento.IdMesaNavigation.IdRestaurante))
        {
            return NotFound();
        }

        RemoverItensVazios(viewModel);

        if (ModelState.IsValid)
        {
            try
            {
                _service.Create(viewModel.ToEntity());
                return RedirectToAction("Details", "Atendimento", new { id = viewModel.IdAtendimento });
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }

        if (!_service.AtendimentoPodeReceberPedidos(viewModel.IdAtendimento))
        {
            CarregarAtendimentos();
            return View(new PedidoViewModel());
        }

        GarantirUmaLinhaDeItem(viewModel);
        CarregarListas(viewModel);
        return View(viewModel);
    }

    public IActionResult Edit(uint? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var pedido = _service.Get(id.Value);
        if (pedido is null || !_usuarioAtual.PodeAcessar(pedido.IdAtendimentoNavigation.IdMesaNavigation.IdRestaurante))
        {
            return NotFound();
        }

        if (!_service.AtendimentoPodeReceberPedidos(pedido.IdAtendimento))
        {
            TempData["Error"] = "Só é possível alterar pedidos de um atendimento em andamento.";
            return RedirectToAction(nameof(Details), new { id });
        }

        var viewModel = pedido.ToViewModel();
        CarregarListas(viewModel);
        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(uint id, PedidoViewModel viewModel)
    {
        if (id != viewModel.Id)
        {
            return NotFound();
        }

        var pedido = _service.Get(id);
        if (pedido is null || !_usuarioAtual.PodeAcessar(pedido.IdAtendimentoNavigation.IdMesaNavigation.IdRestaurante))
        {
            return NotFound();
        }

        // O atendimento de um pedido não muda: usa o valor do banco, não o do formulário.
        viewModel.IdAtendimento = pedido.IdAtendimento;
        ModelState.Remove(nameof(viewModel.IdAtendimento));
        RemoverItensVazios(viewModel);

        if (ModelState.IsValid)
        {
            try
            {
                _service.Update(viewModel.ToEntity());
                return RedirectToAction("Details", "Atendimento", new { id = viewModel.IdAtendimento });
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }

        GarantirUmaLinhaDeItem(viewModel);
        CarregarListas(viewModel);
        return View(viewModel);
    }

    public IActionResult Delete(uint? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var pedido = _service.Get(id.Value);
        if (pedido is null || !_usuarioAtual.PodeAcessar(pedido.IdAtendimentoNavigation.IdMesaNavigation.IdRestaurante))
        {
            return NotFound();
        }
        return View(pedido.ToViewModel());
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(uint id)
    {
        var pedido = _service.Get(id);
        if (pedido is null || !_usuarioAtual.PodeAcessar(pedido.IdAtendimentoNavigation.IdMesaNavigation.IdRestaurante))
        {
            return NotFound();
        }

        try
        {
            _service.Delete(id);
            return RedirectToAction("Details", "Atendimento", new { id = pedido.IdAtendimento });
        }
        catch (Exception ex) when (ex is ArgumentException or DbUpdateException)
        {
            TempData["Error"] = ex is ArgumentException
                ? ex.Message
                : "Não foi possível excluir este pedido.";
            return RedirectToAction(nameof(Index), new { idAtendimento = pedido.IdAtendimento });
        }
    }

    /// <summary>
    /// Ignora as linhas de item que ficaram sem item selecionado no formulário.
    /// </summary>
    private void RemoverItensVazios(PedidoViewModel viewModel)
    {
        viewModel.Itens = viewModel.Itens.Where(item => item.IdItemCardapio != 0).ToList();

        foreach (var chave in ModelState.Keys.Where(chave => chave.StartsWith("Itens[")).ToList())
        {
            ModelState.Remove(chave);
        }

        for (var i = 0; i < viewModel.Itens.Count; i++)
        {
            if (viewModel.Itens[i].Quantidade is < 1 or > 999)
            {
                ModelState.AddModelError($"Itens[{i}].Quantidade", "A quantidade deve ser de 1 a 999.");
            }
        }
    }

    private static void GarantirUmaLinhaDeItem(PedidoViewModel viewModel)
    {
        if (viewModel.Itens.Count == 0)
        {
            viewModel.Itens.Add(new PedidoItemViewModel());
        }
    }

    private void CarregarAtendimentos()
    {
        var atendimentos = _atendimentoService.GetAll()
            .Where(atendimento => atendimento.Status == "I")
            .Where(atendimento => _usuarioAtual.PodeAcessar(atendimento.IdMesaNavigation.IdRestaurante))
            .Select(atendimento => new
            {
                atendimento.Id,
                Descricao = $"#{atendimento.Id} - Mesa {atendimento.IdMesaNavigation.Identificacao} - {atendimento.IdMesaNavigation.IdRestauranteNavigation.Nome}"
            });

        ViewBag.Atendimentos = new SelectList(atendimentos, "Id", "Descricao");
    }

    /// <summary>
    /// Carrega o cabeçalho do atendimento e as listas de garçons e itens do restaurante da mesa.
    /// </summary>
    private void CarregarListas(PedidoViewModel viewModel)
    {
        var atendimento = _atendimentoService.Get(viewModel.IdAtendimento);
        if (atendimento is null)
        {
            return;
        }

        var idRestaurante = atendimento.IdMesaNavigation.IdRestaurante;
        viewModel.IdentificacaoMesa = atendimento.IdMesaNavigation.Identificacao;
        viewModel.NomeRestaurante = atendimento.IdMesaNavigation.IdRestauranteNavigation.Nome;

        var garcons = _funcionarioService.GetAll()
            .Where(funcionario => funcionario.IdRestaurante == idRestaurante);
        ViewBag.Garcons = new SelectList(garcons, "Id", "Nome");

        var cultura = CultureInfo.GetCultureInfo("pt-BR");
        ViewBag.Itens = _itemCardapioService.GetAll()
            .Where(item => item.IdRestaurante == idRestaurante && item.Ativo == 1)
            .OrderBy(item => item.Nome)
            .Select(item => new SelectListItem
            {
                Value = item.Id.ToString(),
                Text = $"{item.Nome} - {(item.Preco ?? 0).ToString("C2", cultura)}"
            })
            .ToList();

        ViewBag.Status = new SelectList(new[]
        {
            new { Valor = "S", Descricao = "Solicitado" },
            new { Valor = "A", Descricao = "Atendido" },
            new { Valor = "C", Descricao = "Cancelado" }
        }, "Valor", "Descricao");
    }
}
