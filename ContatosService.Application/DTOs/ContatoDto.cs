using ContatosService.Domain.Enums;

namespace ContatosService.Application.DTOs
{
    public class ContatoDto
    {
        public Guid Id { get; set; }
        public string Nome { get; set; }
        public DateOnly DataNascimento { get; set; }
        public Sexo Sexo { get; set; }
        public int Idade { get; set; }
    }
}
