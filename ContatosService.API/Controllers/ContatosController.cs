using ContatosService.Application.DTOs;
using ContatosService.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ContatosService.API.Controllers
{
    [ApiController]
    [Route("api/contatos")]
    public class ContatosController : ControllerBase
    {
        private readonly IContatoService _service;

        public ContatosController(IContatoService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Criar([FromBody] CriarContatoDto contato)
        {
            var id = await _service.Criar(contato);

            return CreatedAtAction(nameof(ObterPorId), new { id }, null);
        }

        [HttpGet]
        public async Task<IActionResult> ObterTodos()
        {
            var contatos = await _service.ObterTodos();

            return Ok(contatos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObterPorId(Guid id)
        {
            var contato = await _service.ObterPorId(id);

            if (contato == null)
                return NotFound();

            return Ok(contato);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Atualizar(Guid id, [FromBody] AtualizarContatoDto dto)
        {
            var atualizado = await _service.Atualizar(id, dto);

            if (!atualizado)
                return NotFound();

            return NoContent();
        }

        [HttpPatch("{id}/desativar")]
        public async Task<IActionResult> Desativar(Guid id)
        {
            var desativado = await _service.Desativar(id);

            if (!desativado)
                return NotFound();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Excluir(Guid id)
        {
            var excluido = await _service.Excluir(id);

            if (!excluido)
                return NotFound();

            return NoContent();
        }
    }
}