using Bushido.Dtos;
using Bushido.Dtos.Responses;
using Bushido.Services;
using Microsoft.AspNetCore.Mvc;

namespace Bushido.Controllers
{
    [ApiController]
    [Route("kumites")]
    public class KumiteController(KumiteService service) : ControllerBase
    {
        private readonly KumiteService _service = service;

    
        [HttpGet("evento/{eventoId}")]
        public async Task<IActionResult> FindByEvento(int eventoId)
        {
            try { return Ok(await _service.FindByEvento(eventoId)); }
            catch (KeyNotFoundException ex) { return NotFound(new { Mensagem = ex.Message }); }
            catch (Exception ex) { return Problem(ex.Message); }
        }


        [HttpPost]

        public async Task<IActionResult> Create(KumiteDto data)
        {
            try
            {
                var criado = await _service.Create(data);

                return CreatedAtAction(nameof(FindByEvento),
                    new { eventoId = criado.EventoId },
                    new
                    {
                        Mensagem = "Luta cadastrada com sucesso",
                        criado.Id,
                        criado.Tipo,
                        criado.Fase,
                        criado.Posicao
                    });
            }
            catch (KeyNotFoundException ex) { return NotFound(new { Mensagem = ex.Message }); }
            catch (InvalidOperationException ex) { return BadRequest(new { Mensagem = ex.Message }); }
            catch (Exception ex) { return Problem(ex.Message); }
        }

        [HttpPut("{id}/tipo")] 
        public async Task<IActionResult> AtualizarTipo(int id, TipoKumiteDto data)
        {
            try
            {
                var kumite = await _service.AtualizarTipo(id, data.Tipo);
                return Ok(new { Mensagem = $"Tipo da luta {id} alterado para '{kumite.Tipo}'" });
            }
            catch (KeyNotFoundException ex) { return NotFound(new { Mensagem = ex.Message }); }
            catch (InvalidOperationException ex) { return Conflict(new { Mensagem = ex.Message }); }
            catch (Exception ex) { return Problem(ex.Message); }
        }

   
        [HttpPost("evento/{eventoId}/categoria/{categoriaId}/gerar")]
        public async Task<IActionResult> GerarChave(
            int eventoId,
            int categoriaId,
            [FromQuery] string tipo = "Eliminatória")
        {
            try
            {
                var lutas = await _service.GerarChave(eventoId, categoriaId, tipo);

                return Ok(new
                {
                    Mensagem = $"Chave gerada com {lutas.Count} luta(s)",
                    Tipo = tipo,
                    TotalLutas = lutas.Count,
                    Lutas = lutas.Select(l => new
                    {
                        l.Id,
                        l.Tipo,
                        l.Fase,
                        l.Posicao,
                        l.Kohai1Id,
                        l.Kohai2Id,
                        l.VencedorId,
                        l.Status
                    })
                });
            }
            catch (KeyNotFoundException ex) { return NotFound(new { Mensagem = ex.Message }); }
            catch (InvalidOperationException ex) { return Conflict(new { Mensagem = ex.Message }); }
            catch (Exception ex) { return Problem(ex.Message); }
        }

        [HttpPut("{id}/resultado")]
        public async Task<IActionResult> RegistrarResultado(int id, ResultadoKumiteDto data)
        {
            try
            {
                var luta = await _service.RegistrarResultado(id, data.VencedorId);

                return Ok(new
                {
                    Mensagem = $"Resultado da luta {id} registrado",
                    LutaId = luta.Id,
                    VencedorId = luta.VencedorId,
                    luta.Status
                });
            }
            catch (KeyNotFoundException ex) { return NotFound(new { Mensagem = ex.Message }); }
            catch (InvalidOperationException ex) { return BadRequest(new { Mensagem = ex.Message }); }
            catch (Exception ex) { return Problem(ex.Message); }
        }

     
        [HttpDelete("evento/{eventoId}/categoria/{categoriaId}")]
        public async Task<IActionResult> DeleteChave(int eventoId, int categoriaId)
        {
            try
            {
                await _service.DeleteChave(eventoId, categoriaId);
                return Ok(new { Mensagem = "Chave excluída com sucesso" });
            }
            catch (KeyNotFoundException ex) { return NotFound(new { Mensagem = ex.Message }); }
            catch (InvalidOperationException ex) { return Conflict(new { Mensagem = ex.Message }); }
            catch (Exception ex) { return Problem(ex.Message); }
        }
    }
}
