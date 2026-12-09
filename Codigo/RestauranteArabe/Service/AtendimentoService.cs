using Core;
using Core.Service;
using Microsoft.EntityFrameworkCore;

namespace Service;

public class AtendimentoService : IAtendimentoService
{
    private readonly RestauranteContext _context;

    public AtendimentoService(RestauranteContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Inicia um novo atendimento em uma mesa e retorna o id do atendimento criado.
    /// </summary>
    /// <param name="atendimento"> O atendimento a ser iniciado. </param>
    /// <returns> O id do atendimento criado. </returns>
    public uint Create(Atendimento atendimento)
    {
        ValidarMesa(atendimento);
        atendimento.DataHoraInicio = DateTime.Now;
        atendimento.Status = "I";
        _context.Atendimentos.Add(atendimento);
        _context.SaveChanges();
        return atendimento.Id;
    }

    /// <summary>
    /// Altera a mesa e o status de um atendimento.
    /// </summary>
    /// <param name="atendimento"> O atendimento com os dados alterados. </param>
    public void Edit(Atendimento atendimento)
    {
        var existente = _context.Atendimentos.Find(atendimento.Id);
        if (existente is null)
        {
            return;
        }

        if (existente.Status == "F")
        {
            throw new ArgumentException("Atendimentos finalizados não podem ser alterados.");
        }

        ValidarMesa(atendimento);
        existente.IdMesa = atendimento.IdMesa;
        existente.Status = atendimento.Status;
        _context.SaveChanges();
    }

    /// <summary>
    /// Finaliza um atendimento em andamento após o pagamento total da conta. A mesa fica disponível para novos atendimentos.
    /// Se o atendimento não for encontrado, nenhuma ação será realizada.
    /// </summary>
    /// <param name="id"> O id do atendimento a ser finalizado. </param>
    public void Finalizar(uint id)
    {
        var atendimento = _context.Atendimentos
            .Include(a => a.Pagamentos)
            .FirstOrDefault(a => a.Id == id);

        if (atendimento is null)
        {
            return;
        }

        if (atendimento.Status != "I")
        {
            throw new ArgumentException("Somente atendimentos em andamento podem ser finalizados.");
        }

        var totalPago = atendimento.Pagamentos.Sum(pagamento => pagamento.Valor);

        if (totalPago < atendimento.Total)
        {
            throw new ArgumentException("O atendimento só pode ser finalizado após o pagamento total da conta.");
        }

        atendimento.Status = "F";
        atendimento.DataHoraFim = DateTime.Now;
        _context.SaveChanges();
    }

    /// <summary>
    /// Exclui um atendimento do banco de dados. Se o atendimento não for encontrado, nenhuma ação será realizada.
    /// </summary>
    /// <param name="id"> O id do atendimento a ser excluído. </param>
    public void Delete(uint id)
    {
        var atendimento = _context.Atendimentos.Find(id);
        if (atendimento is null)
        {
            return;
        }

        _context.Atendimentos.Remove(atendimento);
        _context.SaveChanges();
    }

    /// <summary>
    /// Obtém um atendimento pelo id, com a mesa, o restaurante e os pedidos registrados.
    /// </summary>
    /// <param name="id"> O id do atendimento. </param>
    /// <returns></returns>
    public Atendimento? Get(uint id)
    {
        return _context.Atendimentos
            .AsNoTracking()
            .Include(atendimento => atendimento.IdMesaNavigation)
                .ThenInclude(mesa => mesa.IdRestauranteNavigation)
            .Include(atendimento => atendimento.Pedidos)
                .ThenInclude(pedido => pedido.IdGarcomNavigation)
            .FirstOrDefault(atendimento => atendimento.Id == id);
    }

    /// <summary>
    /// Obtém todos os atendimentos, do mais recente para o mais antigo.
    /// </summary>
    /// <returns></returns>
    public IEnumerable<Atendimento> GetAll()
    {
        return _context.Atendimentos
            .AsNoTracking()
            .Include(atendimento => atendimento.IdMesaNavigation)
                .ThenInclude(mesa => mesa.IdRestauranteNavigation)
            .OrderByDescending(atendimento => atendimento.DataHoraInicio)
            .ToList();
    }

    /// <summary>
    /// Obtém as mesas que não possuem atendimento em andamento.
    /// </summary>
    /// <param name="idAtendimento"> Atendimento ignorado na verificação (usado na edição). </param>
    /// <returns></returns>
    public IEnumerable<Mesa> GetMesasDisponiveis(uint idAtendimento = 0)
    {
        return _context.Mesas
            .AsNoTracking()
            .Include(mesa => mesa.IdRestauranteNavigation)
            .Where(mesa => !mesa.Atendimentos.Any(atendimento => atendimento.Status == "I" && atendimento.Id != idAtendimento))
            .OrderBy(mesa => mesa.Identificacao)
            .ToList();
    }

    private void ValidarMesa(Atendimento atendimento)
    {
        var mesaOcupada = _context.Atendimentos.Any(outro =>
            outro.IdMesa == atendimento.IdMesa && outro.Status == "I" && outro.Id != atendimento.Id);

        if (mesaOcupada)
        {
            throw new ArgumentException("Esta mesa já possui um atendimento em andamento.");
        }
    }
}
