using Core;
using Core.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RestauranteWeb.Helpers;
using RestauranteWeb.Mappers;
using RestauranteWeb.Models;
using Service;

namespace RestauranteWeb.Controllers
{
    [Authorize]
    public class PagamentoController : Controller
    {
        private readonly IAtendimentoService atendimentoService;
        private readonly IPagamentoService pagamentoService;
        private readonly IFormaPagamentoService formaPagamentoService;
        private readonly UsuarioAtual usuarioAtual;

        public PagamentoController(IAtendimentoService atendimentoService, IPagamentoService pagamentoService, IFormaPagamentoService formaPagamentoService, UsuarioAtual usuarioAtual)
        {
            this.atendimentoService = atendimentoService;
            this.pagamentoService = pagamentoService;
            this.formaPagamentoService = formaPagamentoService;
            this.usuarioAtual = usuarioAtual;
        }

        // GET: PagamentoController/Create
        public IActionResult Create(uint? idAtendimento)
        {
            if(idAtendimento is null)
                return NotFound();

            var atendimento = atendimentoService.Get(idAtendimento.Value);

            if(atendimento is null || atendimento.Status != "I" || !usuarioAtual.PodeAcessar(atendimento.IdMesaNavigation.IdRestaurante))
                return NotFound();

            var viewModel = new PagamentoViewModel
            {
                IdAtendimento = atendimento.Id
            };

            CarregarDados(viewModel, atendimento);

            return PartialView("_PagamentoModal", viewModel);
        }


        // POST: PagamentoController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(PagamentoViewModel viewModel)
        {
            var atendimento = atendimentoService.Get(viewModel.IdAtendimento);

            if(atendimento is null || atendimento.Status != "I" || !usuarioAtual.PodeAcessar(atendimento.IdMesaNavigation.IdRestaurante))
                return NotFound();

            CarregarDados(viewModel, atendimento);

            if(viewModel.Valor > viewModel.SaldoRestante)
            {
                ModelState.AddModelError(
                    nameof(viewModel.Valor),
                    "O pagamento não pode ultrapassar o saldo restante.");
            }

            if(!ModelState.IsValid)
                return PartialView("_PagamentoModal", viewModel);

            try
            {
                pagamentoService.Create(viewModel.ToEntity());

                ModelState.Clear();

                viewModel.Valor = 0;
                viewModel.IdFormaPagamento = null;

                TempData["Sucesso"] = "Pagamento registrado com sucesso!";

                CarregarDados(viewModel, atendimento);

                return PartialView("_PagamentoModal", viewModel);
            }
            catch(ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);

                CarregarDados(viewModel, atendimento);

                return PartialView("_PagamentoModal", viewModel);
            }
        }


        private void CarregarDados(PagamentoViewModel viewModel, Atendimento atendimento)
        {
            viewModel.IdentificacaoMesa = atendimento.IdMesaNavigation.Identificacao;
            viewModel.TotalAtendimento = atendimento.Total;
            viewModel.TotalPago = this.pagamentoService.GetTotalPago(atendimento.Id);
            viewModel.SaldoRestante = viewModel.TotalAtendimento - viewModel.TotalPago;
            viewModel.TotalConta = atendimento.TotalConta;
            viewModel.TotalServico = atendimento.TotalServico;
            viewModel.TotalDesconto = atendimento.TotalDesconto;
            viewModel.ListaFormasPagamento = this.formaPagamentoService.GetAll()
                    .Select(forma => new SelectListItem
                    {
                        Value = forma.Id.ToString(),
                        Text = forma.Nome
                    });
            viewModel.HistoricoPagamentos = this.pagamentoService.GetByAtendimento(atendimento.Id)
                    .Select(pagamento => pagamento.ToHistoricoViewModel())
                    .ToList();
        }
    }
}
