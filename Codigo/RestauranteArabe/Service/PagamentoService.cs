using Core;
using Core.Service;
using Microsoft.EntityFrameworkCore;

namespace Service;

public class PagamentoService : IPagamentoService
{
    private readonly RestauranteContext context;

    public PagamentoService(RestauranteContext context)
    {
        this.context = context;
    }

    /// <summary>
    /// Registra um pagamento em um atendimento.
    /// </summary>
    /// <param name="pagamento"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentException"></exception>
    public uint Create(Pagamento pagamento)
    {
        if(pagamento.Valor <= 0)
        {
            throw new ArgumentException("O valor do pagamento deve ser maior que zero.");
        }

        var atendimento = context.Atendimentos
            .Include(a => a.Pagamentos)
            .FirstOrDefault(a => a.Id == pagamento.IdAtendimento);

        if(atendimento is null)
        {
            throw new ArgumentException( "Atendimento não encontrado.");
        }

        if(atendimento.Status != "I")
        {
            throw new ArgumentException("Não é possível pagar um atendimento que não está em andamento.");
        }

        var formaPagamentoExiste = context.Formapagamentos
            .Any(f => f.Id == pagamento.IdFormaPagamento);

        if(!formaPagamentoExiste)
        {
            throw new ArgumentException("Forma de pagamento não encontrada.");
        }

        var totalPago = atendimento.Pagamentos
            .Sum(p => p.Valor);

        var saldoRestante = atendimento.Total - totalPago;

        if(pagamento.Valor > saldoRestante)
        {
            throw new ArgumentException("O pagamento não pode ultrapassar o saldo restante.");
        }

        pagamento.DataHora = DateTime.Now;

        context.Pagamentos.Add(pagamento);
        context.SaveChanges();

        return pagamento.Id;
    }

    /// <summary>
    /// Busca os pagamentos de um atendimento.
    /// </summary>
    /// <param name="idAtendimento"></param>
    /// <returns></returns>
    public IEnumerable<Pagamento> GetByAtendimento(uint idAtendimento)
    {
        return context.Pagamentos
            .AsNoTracking()
            .Include(p => p.IdFormaPagamentoNavigation)
            .Where(p => p.IdAtendimento == idAtendimento)
            .OrderBy(p => p.DataHora)
            .ToList();
    }

    /// <summary>
    /// Calcula o total pago em um atendimento.
    /// </summary>
    /// <param name="idAtendimento"></param>
    /// <returns></returns>
    public decimal GetTotalPago(uint idAtendimento)
    {
        return context.Pagamentos
            .Where(p => p.IdAtendimento == idAtendimento)
            .Sum(p => (decimal?)p.Valor) ?? 0m;
    }
}
