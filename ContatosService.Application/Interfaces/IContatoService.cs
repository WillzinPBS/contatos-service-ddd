using ContatosService.Application.DTOs;

namespace ContatosService.Application.Interfaces
{
    public interface IContatoService
    {
        Task<Guid> Criar(CriarContatoDto contato);
        Task<IEnumerable<ContatoDto>> ObterTodos();
        Task<ContatoDto?> ObterPorId(Guid id);
        Task<bool> Atualizar(Guid id, AtualizarContatoDto contato);
        Task<bool> Excluir(Guid id);
        Task<bool> Desativar(Guid id);
    }
}
