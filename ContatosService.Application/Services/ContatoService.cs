using ContatosService.Application.DTOs;
using ContatosService.Application.Interfaces;
using ContatosService.Domain.Entities;
using ContatosService.Domain.Interfaces;

namespace ContatosService.Application.Services
{
    public class ContatoService : IContatoService
    {
        private readonly IContatoRepository _repository;

        public ContatoService(IContatoRepository repository)
        {
            _repository = repository;
        }

        public async Task<Guid> Criar(CriarContatoDto dto)
        {
            var contato = new Contato(dto.Nome, dto.DataNascimento, dto.Sexo);

            await _repository.Criar(contato);

            return contato.Id;
        }

        public async Task<IEnumerable<ContatoDto>> ObterTodos()
        {
            var contatos = await _repository.ObterTodosAtivos();

            return contatos.Select(c => new ContatoDto
            {
                Id = c.Id,
                Nome = c.Nome,
                DataNascimento = c.DataNascimento,
                Sexo = c.Sexo,
                Idade = c.Idade
            });
        }

        public async Task<ContatoDto?> ObterPorId(Guid id)
        {
            var contato = await _repository.ObterPorId(id);

            if (contato == null)
                return null;

            return new ContatoDto
            {
                Id = contato.Id,
                Nome = contato.Nome,
                DataNascimento = contato.DataNascimento,
                Sexo = contato.Sexo,
                Idade = contato.Idade
            };
        }

        public async Task<bool> Atualizar(Guid id, AtualizarContatoDto dto)
        {
            var contato = await _repository.ObterPorId(id);

            if (contato == null)
                return false;

            contato.Atualizar(dto.Nome, dto.DataNascimento, dto.Sexo);

            await _repository.Atualizar(contato);

            return true;
        }

        public async Task<bool> Desativar(Guid id)
        {
            var contato = await _repository.ObterPorId(id);

            if (contato == null)
                return false;

            contato.Desativar();

            await _repository.Atualizar(contato);

            return true;
        }

        public async Task<bool> Excluir(Guid id)
        {
            var contato = await _repository.ObterPorIdTodos(id);

            if (contato == null)
                return false;

            await _repository.Excluir(id);

            return true;
        }
    }
}