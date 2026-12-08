using Core;
using RestauranteWeb.Models;

namespace RestauranteWeb.Mappers;

public static class PedidoMapper
{
    public static PedidoViewModel ToViewModel(this Pedido pedido)
    {
        return new PedidoViewModel
        {
            Id = pedido.Id,
            IdAtendimento = pedido.IdAtendimento,
            IdGarcom = pedido.IdGarcom,
            Status = pedido.Status,
            DataHoraSolicitacao = pedido.DataHoraSolicitacao,
            DaaHoraAtendimento = pedido.DaaHoraAtendimento,
            IdentificacaoMesa = pedido.IdAtendimentoNavigation?.IdMesaNavigation?.Identificacao,
            NomeRestaurante = pedido.IdAtendimentoNavigation?.IdMesaNavigation?.IdRestauranteNavigation?.Nome,
            NomeGarcom = pedido.IdGarcomNavigation?.Nome,
            DescricaoStatus = DescreverStatus(pedido.Status),
            Itens = pedido.Pedidoitemcardapios
                .OrderBy(item => item.IdItemCardapioNavigation?.Nome)
                .Select(item => new PedidoItemViewModel
                {
                    IdItemCardapio = item.IdItemCardapio,
                    Quantidade = item.Quantidade,
                    NomeItem = item.IdItemCardapioNavigation?.Nome,
                    PrecoUnitario = item.IdItemCardapioNavigation?.Preco ?? 0
                })
                .ToList()
        };
    }

    public static Pedido ToEntity(this PedidoViewModel viewModel)
    {
        return new Pedido
        {
            Id = viewModel.Id,
            IdAtendimento = viewModel.IdAtendimento,
            IdGarcom = viewModel.IdGarcom,
            Status = viewModel.Status,
            Pedidoitemcardapios = viewModel.Itens
                .Select(item => new Pedidoitemcardapio
                {
                    IdItemCardapio = item.IdItemCardapio,
                    Quantidade = item.Quantidade
                })
                .ToList()
        };
    }

    public static string DescreverStatus(string status)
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
