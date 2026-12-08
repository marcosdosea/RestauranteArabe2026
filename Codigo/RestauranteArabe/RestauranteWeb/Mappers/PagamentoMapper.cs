
using Core;
using RestauranteWeb.Models;

namespace RestauranteWeb.Mappers;

public static class PagamentoMapper
{
    public static Pagamento ToEntity(this PagamentoViewModel viewModel)
    {
        return new Pagamento
        {
            IdAtendimento = viewModel.IdAtendimento,
            IdFormaPagamento = viewModel.IdFormaPagamento!.Value,
            Valor = viewModel.Valor
        };
    }

    public static PagamentoHistoricoViewModel ToHistoricoViewModel(
        this Pagamento pagamento)
    {
        return new PagamentoHistoricoViewModel
        {
            DataHora = pagamento.DataHora,
            Valor = pagamento.Valor,
            NomeFormaPagamento = pagamento.IdFormaPagamentoNavigation.Nome
        };
    }
}
