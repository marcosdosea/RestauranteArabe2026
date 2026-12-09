using System.Collections.Generic;

namespace Core.Service
{
    public interface IAtendimentoService
    {
        uint Create(Atendimento atendimento);
        void Edit(Atendimento atendimento);
        void Delete(uint id);
        Atendimento? Get(uint id);
        IEnumerable<Atendimento> GetAll();
        IEnumerable<Mesa> GetMesasDisponiveis(uint idAtendimento = 0);
        void Finalizar(uint id);
    }
}
