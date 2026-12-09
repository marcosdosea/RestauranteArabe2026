using System.ComponentModel.DataAnnotations;

namespace RestauranteWeb.Models;

public class AtendimentoViewModel
{
    public uint Id { get; set; }

    [Display(Name = "Início")]
    public DateTime DataHoraInicio { get; set; }

    [Display(Name = "Fim")]
    public DateTime? DataHoraFim { get; set; }

    [RegularExpression("^[ICF]$", ErrorMessage = "Selecione um status válido.")]
    [Display(Name = "Status")]
    public string Status { get; set; } = "I";

    [Display(Name = "Total da conta")]
    public decimal TotalConta { get; set; }

    [Display(Name = "Taxa de serviço")]
    public decimal TotalServico { get; set; }

    [Display(Name = "Desconto")]
    public decimal TotalDesconto { get; set; }

    [Display(Name = "Total")]
    public decimal Total { get; set; }

    [Display(Name = "Total pago")]
    public decimal TotalPago { get; set; }

    [Range(1, uint.MaxValue, ErrorMessage = "Selecione a mesa.")]
    [Display(Name = "Mesa")]
    public uint IdMesa { get; set; }

    [Display(Name = "Mesa")]
    public string? IdentificacaoMesa { get; set; }

    [Display(Name = "Restaurante")]
    public string? NomeRestaurante { get; set; }

    [Display(Name = "Status")]
    public string? DescricaoStatus { get; set; }

    [Display(Name = "Pedidos")]
    public List<AtendimentoPedidoViewModel> Pedidos { get; set; } = new();
}

public class AtendimentoPedidoViewModel
{
    public uint Id { get; set; }

    [Display(Name = "Solicitado em")]
    public DateTime DataHoraSolicitacao { get; set; }

    [Display(Name = "Garçom")]
    public string? NomeGarcom { get; set; }

    [Display(Name = "Status")]
    public string? DescricaoStatus { get; set; }
}
