using Bushido.Dtos;
using Bushido.Dtos.Responses;
using Bushido.Services;
using Microsoft.AspNetCore.Mvc;

namespace Bushido.Controllers
{
    [ApiController]
    [Route("eventos/{eventoId:int}/kohais/{kohaiId:int}")]
    public class InscricaoCategoriaController : ControllerBase
    {
        private readonly InscricaoCategoriaService _service;

        public InscricaoCategoriaController(InscricaoCategoriaService service)
            => _service = service;

        [HttpPost]
        public async Task<IActionResult> InscreverEvento(int eventoId, int kohaiId)
        {
            try
            {
                var ek = await _service.InscreverNoEvento(eventoId, kohaiId);
                return Ok(ek);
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

        [HttpGet("categorias")]
        public async Task<IActionResult> ListarCategorias(int eventoId, int kohaiId)
        {
            try
            {
                return Ok(await _service.ListarCategoriasDoAtleta(eventoId, kohaiId));
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new MensagemDto(ex.Message));
            }
        }

        [HttpPost("categorias/{categoriaId:int}")]
        public async Task<IActionResult> InscreverCategoria(
            int eventoId, int kohaiId, int categoriaId,
            [FromQuery] bool forcar = false)
        {
            try
            {
                var i = await _service.InscreverNaCategoria(
                    eventoId, kohaiId, categoriaId, forcar);
                return Ok(i);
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

        [HttpDelete("categorias/{categoriaId:int}")]
        public async Task<IActionResult> RemoverCategoria(
            int eventoId, int kohaiId, int categoriaId)
        {
            try
            {
                await _service.RemoverDaCategoria(eventoId, kohaiId, categoriaId);
                return Ok(new MensagemDto("Removido da categoria."));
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

        [HttpDelete]
        public async Task<IActionResult> Cancelar(int eventoId, int kohaiId)
        {
            try
            {
                await _service.CancelarInscricaoNoEvento(eventoId, kohaiId);
                return Ok(new MensagemDto("Inscrição no evento cancelada."));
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
