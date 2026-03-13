using ContatosService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ContatosService.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Contato> Contatos { get; set; }
    }
}
