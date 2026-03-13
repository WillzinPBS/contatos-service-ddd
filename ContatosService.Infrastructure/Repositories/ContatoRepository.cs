using ContatosService.Domain.Entities;
using ContatosService.Domain.Interfaces;
using ContatosService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ContatosService.Infrastructure.Repositories
{
    public class ContatoRepository : IContatoRepository
    {
        private readonly AppDbContext _context;

        public ContatoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task Criar(Contato contato)
        {
            await _context.Contatos.AddAsync(contato);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Contato>> ObterTodosAtivos()
        {
            return await _context.Contatos.Where(c => c.Ativo).AsNoTracking().ToListAsync();
        }

        public async Task<Contato?> ObterPorId(Guid id)
        {
            return await _context.Contatos.AsNoTracking().SingleOrDefaultAsync(c => c.Id == id && c.Ativo);
        }

        public async Task<Contato?> ObterPorIdTodos(Guid id)
        {
            return await _context.Contatos.AsNoTracking().SingleOrDefaultAsync(c => c.Id == id);
        }

        public async Task Atualizar(Contato contato)
        {
            _context.Contatos.Update(contato);
            await _context.SaveChangesAsync();
        }

        public async Task Excluir(Guid id)
        {
            var contato = await _context.Contatos.FindAsync(id);

            if (contato == null)
                return;

            _context.Contatos.Remove(contato);
            await _context.SaveChangesAsync();
        }
    }
}