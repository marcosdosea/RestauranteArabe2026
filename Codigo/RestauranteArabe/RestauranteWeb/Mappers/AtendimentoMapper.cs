using Core;
using Mapster;
using RestauranteWeb.Models;

namespace RestauranteWeb.Mappers;

public static class AtendimentoMapper
{
    public static AtendimentoViewModel ToViewModel(this Atendimento atendimento)
    {
        var viewModel = atendimento.Adapt<AtendimentoViewModel>();
        viewModel.IdentificacaoMesa = atendimento.IdMesaNavigation?.Identificacao;
        viewModel.NomeRestaurante = atendimento.IdMesaNavigation?.IdRestauranteNavigation?.Nome;
        viewModel.DescricaoStatus = DescreverStatusAtendimento(atendimento.Status);
        viewModel.Pedidos = atendimento.Pedidos
            .OrderBy(pedido => pedido.DataHoraSolicitacao)
            .Select(pedido => new AtendimentoPedidoViewModel
            {
                Id = pedido.Id,
                DataHoraSolicitacao = pedido.DataHoraSolicitacao,
                NomeGarcom = pedido.IdGarcomNavigation?.Nome,
                DescricaoStatus = DescreverStatusPedido(pedido.Status)
            })
            .ToList();
        return viewModel;
    }

    public static Atendimento ToEntity(this AtendimentoViewModel viewModel)
    {
        return new Atendimento
        {
            Id = viewModel.Id,
            IdMesa = viewModel.IdMesa,
            Status = viewModel.Status
        };
    }

    private static string DescreverStatusAtendimento(string status)
    {
        return status switch
        {
            "I" => "Iniciado",
            "C" => "Cancelado",
            "F" => "Finalizado",
            _ => status
        };
    }

    private static string DescreverStatusPedido(string status)
    {
        return status switch
        {
            "S" => "Solicitado",
            "C" => "Cancelado",
            "A" => "Atendido",
            _ => status
        };
    }
}
