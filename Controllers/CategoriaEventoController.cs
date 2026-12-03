using Bushido.Dtos;
using Bushido.Dtos.Responses;
using Bushido.Services;
using Microsoft.AspNetCore.Mvc;

namespace Bushido.Controllers
{
    [ApiController]
    [Route("eventos/{eventoId:int}/categorias")]
    public class CategoriaEventoController : ControllerBase
    {
        private readonly CategoriaEventoService _service;

        public CategoriaEventoController(CategoriaEventoService service)
            => _service = service;

        [HttpGet]
        public async Task<IActionResult> Listar(int eventoId)
        {
            try
            {
                return Ok(await _service.Listar(eventoId));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new MensagemDto(ex.Message));
            }
        }

        [HttpGet("{categoriaId:int}/atletas")]
        public async Task<IActionResult> Atletas(int eventoId, int categoriaId)
        {
            try
            {
                return Ok(await _service.ListarAtletas(eventoId, categoriaId));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new MensagemDto(ex.Message));
            }
        }

        [HttpPost("{categoriaId:int}")]
        public async Task<IActionResult> Vincular(int eventoId, int categoriaId)
        {
            try
            {
                await _service.Vincular(eventoId, categoriaId);
                return Ok(new MensagemDto(
                    $"Categoria {categoriaId} vinculada ao evento {eventoId}."));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new MensagemDto(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new MensagemDto(ex.Message));
            }
        }

        [HttpDelete("{categoriaId:int}")]
        public async Task<IActionResult> Remover(int eventoId, int categoriaId)
        {
            try
            {
                await _service.Remover(eventoId, categoriaId);
                return Ok(new MensagemDto(
                    $"Categoria {categoriaId} desvinculada do evento {eventoId}."));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new MensagemDto(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new MensagemDto(ex.Message));
            }
        }
    }
}
