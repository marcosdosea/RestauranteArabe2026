using Core;
using Core.Service;
using Microsoft.EntityFrameworkCore;

namespace Service;

public class PedidoService : IPedidoService
{
    private readonly RestauranteContext _context;

    public PedidoService(RestauranteContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Registra um novo pedido em um atendimento em andamento e atualiza o total da conta.
    /// </summary>
    /// <param name="pedido"> O pedido com o garçom e os itens solicitados. </param>
    /// <returns> O id do pedido criado. </returns>
    public uint Create(Pedido pedido)
    {
        var itens = AgruparItens(pedido.Pedidoitemcardapios);
        Validar(pedido, itens);

        using var transacao = _context.Database.BeginTransaction();

        pedido.DataHoraSolicitacao = DateTime.Now;
        pedido.DaaHoraAtendimento = pedido.DataHoraSolicitacao;
        pedido.Status = "S";
        pedido.Pedidoitemcardapios = itens;
        _context.Pedidos.Add(pedido);
        _context.SaveChanges();

        RecalcularTotais(pedido.IdAtendimento);
        transacao.Commit();
        return pedido.Id;
    }

    /// <summary>
    /// Altera o garçom, o status e os itens de um pedido e atualiza o total da conta.
    /// </summary>
    /// <param name="pedido"> O pedido com os dados alterados. </param>
    public void Update(Pedido pedido)
    {
        var existente = _context.Pedidos
            .Include(p => p.Pedidoitemcardapios)
            .FirstOrDefault(p => p.Id == pedido.Id);

        if (existente is null)
        {
            return;
        }

        if (pedido.Status is not ("S" or "C" or "A"))
        {
            throw new ArgumentException("Selecione um status válido para o pedido.");
        }

        pedido.IdAtendimento = existente.IdAtendimento;
        var itens = AgruparItens(pedido.Pedidoitemcardapios);
        Validar(pedido, itens);

        using var transacao = _context.Database.BeginTransaction();

        if (pedido.Status == "A" && existente.Status != "A")
        {
            existente.DaaHoraAtendimento = DateTime.Now;
        }

        existente.IdGarcom = pedido.IdGarcom;
        existente.Status = pedido.Status;
        _context.Pedidoitemcardapios.RemoveRange(existente.Pedidoitemcardapios);
        _context.SaveChanges();

        foreach (var item in itens)
        {
            item.IdPedido = existente.Id;
            _context.Pedidoitemcardapios.Add(item);
        }
        _context.SaveChanges();

        RecalcularTotais(existente.IdAtendimento);
        transacao.Commit();
    }

    /// <summary>
    /// Exclui um pedido e seus itens e atualiza o total da conta.
    /// Se o pedido não for encontrado, nenhuma ação será realizada.
    /// </summary>
    /// <param name="id"> O id do pedido a ser excluído. </param>
    public void Delete(uint id)
    {
        var pedido = _context.Pedidos
            .Include(p => p.Pedidoitemcardapios)
            .FirstOrDefault(p => p.Id == id);

        if (pedido is null)
        {
            return;
        }

        if (!AtendimentoPodeReceberPedidos(pedido.IdAtendimento))
        {
            throw new ArgumentException("Só é possível excluir pedidos de um atendimento em andamento.");
        }

        using var transacao = _context.Database.BeginTransaction();

        _context.Pedidoitemcardapios.RemoveRange(pedido.Pedidoitemcardapios);
        _context.Pedidos.Remove(pedido);
        _context.SaveChanges();

        RecalcularTotais(pedido.IdAtendimento);
        transacao.Commit();
    }

    /// <summary>
    /// Obtém um pedido pelo id, com o atendimento, a mesa, o garçom e os itens.
    /// </summary>
    /// <param name="id"> O id do pedido. </param>
    /// <returns></returns>
    public Pedido? Get(uint id)
    {
        return ConsultaCompleta().FirstOrDefault(pedido => pedido.Id == id);
    }

    /// <summary>
    /// Obtém todos os pedidos, do mais recente para o mais antigo.
    /// </summary>
    /// <returns></returns>
    public IEnumerable<Pedido> GetAll()
    {
        return ConsultaCompleta()
            .OrderByDescending(pedido => pedido.DataHoraSolicitacao)
            .ToList();
    }

    /// <summary>
    /// Obtém os pedidos de um atendimento, do mais antigo para o mais recente.
    /// </summary>
    /// <param name="idAtendimento"> O id do atendimento. </param>
    /// <returns></returns>
    public IEnumerable<Pedido> GetByAtendimento(uint idAtendimento)
    {
        return ConsultaCompleta()
            .Where(pedido => pedido.IdAtendimento == idAtendimento)
            .OrderBy(pedido => pedido.DataHoraSolicitacao)
            .ToList();
    }

    /// <summary>
    /// Obtém os pedidos com um status (S - Solicitado, C - Cancelado, A - Atendido).
    /// </summary>
    /// <param name="status"> O status desejado. </param>
    /// <returns></returns>
    public IEnumerable<Pedido> GetByStatus(string status)
    {
        return ConsultaCompleta()
            .Where(pedido => pedido.Status == status)
            .OrderBy(pedido => pedido.DataHoraSolicitacao)
            .ToList();
    }

    /// <summary>
    /// Indica se o atendimento existe e está em andamento (status I).
    /// </summary>
    /// <param name="idAtendimento"> O id do atendimento. </param>
    /// <returns></returns>
    public bool AtendimentoPodeReceberPedidos(uint idAtendimento)
    {
        return _context.Atendimentos.Any(atendimento => atendimento.Id == idAtendimento && atendimento.Status == "I");
    }

    private IQueryable<Pedido> ConsultaCompleta()
    {
        return _context.Pedidos
            .AsNoTracking()
            .Include(pedido => pedido.IdAtendimentoNavigation)
                .ThenInclude(atendimento => atendimento.IdMesaNavigation)
                    .ThenInclude(mesa => mesa.IdRestauranteNavigation)
            .Include(pedido => pedido.IdGarcomNavigation)
            .Include(pedido => pedido.Pedidoitemcardapios)
                .ThenInclude(item => item.IdItemCardapioNavigation);
    }

    /// <summary>
    /// Junta itens repetidos somando as quantidades, já que o mesmo item só pode aparecer uma vez por pedido.
    /// </summary>
    private static List<Pedidoitemcardapio> AgruparItens(IEnumerable<Pedidoitemcardapio> itens)
    {
        return itens
            .GroupBy(item => item.IdItemCardapio)
            .Select(grupo => new Pedidoitemcardapio
            {
                IdItemCardapio = grupo.Key,
                Quantidade = grupo.Sum(item => item.Quantidade)
            })
            .ToList();
    }

    private void Validar(Pedido pedido, List<Pedidoitemcardapio> itens)
    {
        var atendimento = _context.Atendimentos
            .Include(a => a.IdMesaNavigation)
            .FirstOrDefault(a => a.Id == pedido.IdAtendimento);

        if (atendimento is null || atendimento.Status != "I")
        {
            throw new ArgumentException("Só é possível registrar pedidos em um atendimento em andamento.");
        }

        var idRestaurante = atendimento.IdMesaNavigation.IdRestaurante;

        var garcomValido = _context.Funcionarios.Any(funcionario =>
            funcionario.Id == pedido.IdGarcom && funcionario.IdRestaurante == idRestaurante);

        if (!garcomValido)
        {
            throw new ArgumentException("Selecione um garçom do restaurante desta mesa.");
        }

        if (itens.Count == 0)
        {
            throw new ArgumentException("Adicione pelo menos um item ao pedido.");
        }

        if (itens.Any(item => item.Quantidade <= 0))
        {
            throw new ArgumentException("A quantidade de cada item deve ser maior que zero.");
        }

        var idsItens = itens.Select(item => item.IdItemCardapio).ToList();
        var itensValidos = _context.Itemcardapios.Count(item =>
            idsItens.Contains(item.Id) && item.IdRestaurante == idRestaurante && item.Ativo == 1);

        if (itensValidos != idsItens.Count)
        {
            throw new ArgumentException("Selecione apenas itens ativos do cardápio deste restaurante.");
        }
    }

    /// <summary>
    /// Soma os itens dos pedidos não cancelados e atualiza o total da conta e o total do atendimento.
    /// A taxa de serviço e o desconto já registrados no atendimento são mantidos.
    /// </summary>
    private void RecalcularTotais(uint idAtendimento)
    {
        var atendimento = _context.Atendimentos
            .Include(a => a.Pagamentos)
            .First(a => a.Id == idAtendimento);

        var totalConta = _context.Pedidoitemcardapios
            .Where(item => item.IdPedidoNavigation.IdAtendimento == idAtendimento
                && item.IdPedidoNavigation.Status != "C")
            .Sum(item => item.Quantidade * (item.IdItemCardapioNavigation.Preco ?? 0));

        var total = totalConta + atendimento.TotalServico - atendimento.TotalDesconto;
        var totalPago = atendimento.Pagamentos.Sum(pagamento => pagamento.Valor);

        if (total < totalPago)
        {
            throw new ArgumentException("Esta alteração deixaria o total da conta menor que o valor já pago.");
        }

        atendimento.TotalConta = totalConta;
        atendimento.Total = total;
        _context.SaveChanges();
    }
}
