using ContatosService.Domain.Entities;
using ContatosService.Domain.Enums;
using FluentAssertions;
using Xunit;

namespace ContatosService.Tests.Domain
{
    public class ContatoTests
    {
        [Fact]
        public void Deve_Criar_Contato_Valido()
        {
            var contato = new Contato(
                "João",
                DateOnly.FromDateTime(DateTime.Now.AddYears(-25)),
                Sexo.Masculino
            );

            contato.Nome.Should().Be("João");
        }

        [Fact]
        public void Deve_Lancar_Excecao_Quando_Nome_For_Vazio()
        {
            var action = () => new Contato(
                "",
                DateOnly.FromDateTime(DateTime.Now.AddYears(-25)),
                Sexo.Masculino
            );

            action.Should().Throw<ArgumentException>()
                .WithMessage("Nome é obrigatório.");
        }

        [Fact]
        public void Deve_Lancar_Excecao_Quando_Data_For_Futura()
        {
            var action = () => new Contato(
                "João",
                DateOnly.FromDateTime(DateTime.Now.AddYears(1)),
                Sexo.Masculino
            );

            action.Should().Throw<ArgumentException>()
                .WithMessage("Data de nascimento não pode ser maior que a data atual.");
        }

        [Fact]
        public void Deve_Lancar_Excecao_Quando_For_Menor_De_Idade()
        {
            var action = () => new Contato(
                "João",
                DateOnly.FromDateTime(DateTime.Now.AddYears(-10)),
                Sexo.Masculino
            );

            action.Should().Throw<ArgumentException>()
                .WithMessage("Contato deve ser maior de idade.");
        }

        [Fact]
        public void Deve_Lancar_Excecao_Quando_Idade_For_Zero()
        {
            var action = () => new Contato(
                "João",
                DateOnly.FromDateTime(DateTime.Now),
                Sexo.Masculino
            );

            action.Should().Throw<ArgumentException>()
                .WithMessage("A idade deve ser maior que 0.");
        }

        [Fact]
        public void Deve_Lancar_Excecao_Quando_Sexo_For_Invalido()
        {
            var action = () => new Contato(
                "João",
                DateOnly.FromDateTime(DateTime.Now.AddYears(-25)),
                (Sexo)999
            );

            action.Should().Throw<ArgumentException>()
                .WithMessage("Sexo inválido.");
        }
    }
}