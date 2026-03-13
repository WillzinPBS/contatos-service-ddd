using ContatosService.Domain.Enums;

namespace ContatosService.Application.DTOs
{
    public class CriarContatoDto
    {
        public string Nome { get; set; }
        public DateOnly DataNascimento { get; set; }
        public Sexo Sexo { get; set; }
    }
}
