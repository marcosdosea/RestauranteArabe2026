
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace RestauranteWeb.Models;

public class PagamentoViewModel
{
    public uint IdAtendimento { get; set; }

    [Display(Name = "Mesa")]
    public string? IdentificacaoMesa { get; set; }

    [Display(Name = "Total da conta")]
    public decimal TotalAtendimento { get; set; }

    [Display(Name = "Total pago")]
    public decimal TotalPago { get; set; }

    [Display(Name = "Total da conta")]
    public decimal TotalConta { get; set; }

    [Display(Name = "Taxa de serviço")]
    public decimal TotalServico { get; set; }

    [Display(Name = "Desconto")]
    public decimal TotalDesconto { get; set; }

    [Display(Name = "Saldo restante")]
    public decimal SaldoRestante { get; set; }

    [Display(Name = "Valor (R$)")]
    [Required(ErrorMessage = "Informe o valor do pagamento.")]
    [Range(typeof(decimal), "0,01", "9999999999", ErrorMessage = "Informe um valor maior que zero.")]
    public decimal Valor { get; set; }

    [Display(Name = "Forma de pagamento *")]
    [Required(ErrorMessage = "Selecione uma forma de pagamento.")]
    public uint? IdFormaPagamento { get; set; }

    [BindNever]
    public IEnumerable<SelectListItem> ListaFormasPagamento { get; set; }
        = new List<SelectListItem>();

    [BindNever]
    public List<PagamentoHistoricoViewModel> HistoricoPagamentos { get; set; }
        = new();
}

public class PagamentoHistoricoViewModel
{
    [Display(Name = "Data")]
    public DateTime DataHora { get; set; }

    [Display(Name = "Forma de pagamento")]
    public string NomeFormaPagamento { get; set; } = string.Empty;

    [Display(Name = "Valor")]
    public decimal Valor { get; set; }
}
