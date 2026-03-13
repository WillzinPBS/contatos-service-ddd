using ContatosService.Application.DTOs;
using ContatosService.Application.Services;
using ContatosService.Domain.Entities;
using ContatosService.Domain.Enums;
using ContatosService.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace ContatosService.Tests.Services
{
    public class ContatosServiceTests
    {
        private readonly Mock<IContatoRepository> _repositoryMock;
        private readonly ContatoService _service;

        public ContatosServiceTests()
        {
            _repositoryMock = new Mock<IContatoRepository>();
            _service = new ContatoService(_repositoryMock.Object);
        }

        [Fact]
        public async Task Deve_Criar_Contato_E_Retornar_Id()
        {
            var dto = new CriarContatoDto
            {
                Nome = "Willian",
                DataNascimento = DateOnly.FromDateTime(DateTime.Now.AddYears(-25)),
                Sexo = Sexo.Masculino
            };

            var id = await _service.Criar(dto);

            id.Should().NotBeEmpty();
            _repositoryMock.Verify(r => r.Criar(It.IsAny<Contato>()), Times.Once);
        }

        [Fact]
        public async Task Deve_Listar_Apenas_Contatos_Ativos()
        {
            var contatos = new List<Contato>
            {
                new Contato("João", DateOnly.FromDateTime(DateTime.Now.AddYears(-30)), Sexo.Masculino),
                new Contato("Maria", DateOnly.FromDateTime(DateTime.Now.AddYears(-22)), Sexo.Feminino)
            };

            _repositoryMock.Setup(r => r.ObterTodosAtivos())
                .ReturnsAsync(contatos);

            var resultado = await _service.ObterTodos();

            resultado.Should().Contain(c => c.Nome == "João");
            resultado.Should().Contain(c => c.Nome == "Maria");
        }

        [Fact]
        public async Task Deve_Retornar_Contato_Por_Id()
        {
            var contato = new Contato(
                "Carlos",
                DateOnly.FromDateTime(DateTime.Now.AddYears(-40)),
                Sexo.Masculino
            );

            _repositoryMock.Setup(r => r.ObterPorId(contato.Id))
                .ReturnsAsync(contato);

            var resultado = await _service.ObterPorId(contato.Id);

            resultado.Should().NotBeNull();
            resultado.Nome.Should().Be("Carlos");
        }

        [Fact]
        public async Task Deve_Atualizar_Contato()
        {
            var contato = new Contato(
                "Pedro",
                DateOnly.FromDateTime(DateTime.Now.AddYears(-20)),
                Sexo.Masculino
            );

            var dto = new AtualizarContatoDto
            {
                Nome = "Pedro Atualizado",
                DataNascimento = DateOnly.FromDateTime(DateTime.Now.AddYears(-21)),
                Sexo = Sexo.Masculino
            };

            _repositoryMock.Setup(r => r.ObterPorId(contato.Id))
                .ReturnsAsync(contato);

            var resultado = await _service.Atualizar(contato.Id, dto);

            resultado.Should().BeTrue();
            _repositoryMock.Verify(r => r.Atualizar(contato), Times.Once);
        }

        [Fact]
        public async Task Nao_Deve_Atualizar_Contato_Inexistente()
        {
            _repositoryMock.Setup(r => r.ObterPorId(It.IsAny<Guid>()))
                .ReturnsAsync((Contato)null);

            var dto = new AtualizarContatoDto
            {
                Nome = "Teste",
                DataNascimento = DateOnly.FromDateTime(DateTime.Now.AddYears(-30)),
                Sexo = Sexo.Masculino
            };

            var resultado = await _service.Atualizar(Guid.NewGuid(), dto);

            resultado.Should().BeFalse();
        }

        [Fact]
        public async Task Deve_Desativar_Contato()
        {
            var contato = new Contato(
                "Marcos",
                DateOnly.FromDateTime(DateTime.Now.AddYears(-35)),
                Sexo.Masculino
            );

            _repositoryMock.Setup(r => r.ObterPorId(contato.Id))
                .ReturnsAsync(contato);

            var resultado = await _service.Desativar(contato.Id);

            resultado.Should().BeTrue();
            _repositoryMock.Verify(r => r.Atualizar(contato), Times.Once);
        }

        [Fact]
        public async Task Nao_Deve_Desativar_Contato_Inexistente()
        {
            _repositoryMock.Setup(r => r.ObterPorId(It.IsAny<Guid>()))
                .ReturnsAsync((Contato)null);

            var resultado = await _service.Desativar(Guid.NewGuid());

            resultado.Should().BeFalse();
        }

        [Fact]
        public async Task Deve_Excluir_Contato()
        {
            var contato = new Contato(
                "Ana",
                DateOnly.FromDateTime(DateTime.Now.AddYears(-28)),
                Sexo.Feminino
            );

            _repositoryMock.Setup(r => r.ObterPorIdTodos(contato.Id))
                .ReturnsAsync(contato);

            var resultado = await _service.Excluir(contato.Id);

            resultado.Should().BeTrue();
            _repositoryMock.Verify(r => r.Excluir(contato.Id), Times.Once);
        }

        [Fact]
        public async Task Nao_Deve_Excluir_Contato_Inexistente()
        {
            _repositoryMock.Setup(r => r.ObterPorIdTodos(It.IsAny<Guid>()))
                .ReturnsAsync((Contato)null);

            var resultado = await _service.Excluir(Guid.NewGuid());

            resultado.Should().BeFalse();
        }
    }
}