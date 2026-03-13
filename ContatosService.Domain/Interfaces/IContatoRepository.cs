using ContatosService.Domain.Entities;

namespace ContatosService.Domain.Interfaces
{
    public interface IContatoRepository
    {
        Task Criar(Contato contato);
        Task<IEnumerable<Contato>> ObterTodosAtivos();
        Task<Contato?> ObterPorId(Guid id);
        Task<Contato?> ObterPorIdTodos(Guid id);
        Task Atualizar(Contato contato);
        Task Excluir(Guid id);
    }
}
