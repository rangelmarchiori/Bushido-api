using Bushido.Dtos;
using Bushido.Dtos.Responses;
using Bushido.Services;
using Microsoft.AspNetCore.Mvc;

namespace Bushido.Controllers
{
    [ApiController]
    [Route("eventos/{eventoId:int}/categorias/{categoriaId:int}/kumite")]
    public class KumiteController : ControllerBase
    {
        private readonly KumiteService _service;

        public KumiteController(KumiteService service) => _service = service;

        [HttpPost]
        public async Task<IActionResult> Gerar(int eventoId, int categoriaId)
        {
            try
            {
                return Ok(await _service.GerarChave(eventoId, categoriaId));
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new MensagemDto(ex.Message));
            }
        }

        [HttpGet]
        public async Task<IActionResult> Obter(int eventoId, int categoriaId)
        {
            try
            {
                return Ok(await _service.Obter(eventoId, categoriaId));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new MensagemDto(ex.Message));
            }
        }

        [HttpPut("lutas/{lutaId:int}")]
        public async Task<IActionResult> Resultado(int lutaId, ResultadoKumiteDto dto)
        {
            try
            {
                return Ok(await _service.RegistrarResultado(
                    lutaId, dto.VencedorLado, dto.PlacarA, dto.PlacarB));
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
        public async Task<IActionResult> Excluir(int eventoId, int categoriaId)
        {
            try
            {
                await _service.Excluir(eventoId, categoriaId);
                return Ok(new MensagemDto("Chave de kumite excluída."));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new MensagemDto(ex.Message));
            }
        }
    }
}
