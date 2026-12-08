using System.ComponentModel.DataAnnotations;

namespace RestauranteWeb.Models;

public class PedidoViewModel
{
    public uint Id { get; set; }

    [Range(1, uint.MaxValue, ErrorMessage = "Selecione o atendimento.")]
    [Display(Name = "Atendimento")]
    public uint IdAtendimento { get; set; }

    [Range(1, uint.MaxValue, ErrorMessage = "Selecione o garçom.")]
    [Display(Name = "Garçom")]
    public uint IdGarcom { get; set; }

    [RegularExpression("^[SCA]$", ErrorMessage = "Selecione um status válido.")]
    [Display(Name = "Status")]
    public string Status { get; set; } = "S";

    [Display(Name = "Solicitado em")]
    public DateTime DataHoraSolicitacao { get; set; }

    [Display(Name = "Atendido em")]
    public DateTime DaaHoraAtendimento { get; set; }

    public List<PedidoItemViewModel> Itens { get; set; } = new();

    [Display(Name = "Mesa")]
    public string? IdentificacaoMesa { get; set; }

    [Display(Name = "Restaurante")]
    public string? NomeRestaurante { get; set; }

    [Display(Name = "Garçom")]
    public string? NomeGarcom { get; set; }

    [Display(Name = "Status")]
    public string? DescricaoStatus { get; set; }

    [Display(Name = "Total do pedido")]
    public decimal Total => Itens.Sum(item => item.Subtotal);
}

public class PedidoItemViewModel
{
    [Display(Name = "Item")]
    public uint IdItemCardapio { get; set; }

    [Range(typeof(decimal), "1", "999", ErrorMessage = "A quantidade deve ser de 1 a 999.")]
    [Display(Name = "Quantidade")]
    public decimal Quantidade { get; set; } = 1;

    [Display(Name = "Item")]
    public string? NomeItem { get; set; }

    [Display(Name = "Preço unitário")]
    public decimal PrecoUnitario { get; set; }

    [Display(Name = "Subtotal")]
    public decimal Subtotal => Quantidade * PrecoUnitario;
}
