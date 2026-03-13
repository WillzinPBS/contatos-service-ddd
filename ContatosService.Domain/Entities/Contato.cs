using ContatosService.Domain.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace ContatosService.Domain.Entities
{
    [Table("contatos")]
    public class Contato
    {
        public Guid Id { get; private set; }
        public string Nome { get; private set; }
        public DateOnly DataNascimento { get; private set; }
        public Sexo Sexo { get; private set; }
        public bool Ativo { get; private set; }
        [NotMapped]
        public int Idade => CalcularIdade(DataNascimento);

        protected Contato() { }

        public Contato(string nome, DateOnly dataNascimento, Sexo sexo)
        {
            Validar(nome, dataNascimento, sexo);

            Id = Guid.NewGuid();
            Nome = nome;
            DataNascimento = dataNascimento;
            Sexo = sexo;
            Ativo = true;
        }

        public void Atualizar(string nome, DateOnly dataNascimento, Sexo sexo)
        {
            Validar(nome, dataNascimento, sexo);

            Nome = nome;
            DataNascimento = dataNascimento;
            Sexo = sexo;
        }

        public void Desativar()
        {
            if (!Ativo)
                throw new InvalidOperationException("Contato já está desativado.");

            Ativo = false;
        }

        private void Validar(string nome, DateOnly dataNascimento, Sexo sexo)
        {
            var hoje = DateOnly.FromDateTime(DateTime.Now);

            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("Nome é obrigatório.");

            if (!Enum.IsDefined(sexo))
                throw new ArgumentException("Sexo inválido.");

            if (dataNascimento > hoje)
                throw new ArgumentException("Data de nascimento não pode ser maior que a data atual.");

            var idade = CalcularIdade(dataNascimento);

            if (idade <= 0)
                throw new ArgumentException("A idade deve ser maior que 0.");

            if (idade < 18)
                throw new ArgumentException("Contato deve ser maior de idade.");
        }

        private int CalcularIdade(DateOnly nascimento)
        {
            var hoje = DateOnly.FromDateTime(DateTime.Now);

            var idade = hoje.Year - nascimento.Year;

            if (hoje.DayOfYear < nascimento.DayOfYear)
                idade--;

            return idade;
        }
    }
}
