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
       public CategoriaEventoController(CategoriaEventoService service) => _service = service;
       [HttpGet]
       public async Task<IActionResult> Listar(int eventoId)
       {
	   try
	   {
	       var categorias = await _service.Listar(eventoId);
	       return Ok(categorias.Select(c => new
	       {
		   c.Id, c.Nome, c.Idade, c.Faixa, c.SexoId, c.PesoMin, c.PesoMax
	       }));
	   }
	   catch (KeyNotFoundException ex) { return NotFound(new { Mensagem = ex.Message }); }
	   catch (Exception ex) { return Problem(ex.Message); }
       }
       [HttpPost("{categoriaId:int}")]
       public async Task<IActionResult> Vincular(int eventoId, int categoriaId)
       {
	   try
        {
            var v = await _service.Vincular(eventoId, categoriaId);
            return Ok(new
            {
                Mensagem = $"Categoria {categoriaId} vinculada ao evento {eventoId}",
                v.EventoId, v.CategoriaId
            });
        }
	   catch (KeyNotFoundException ex) { return NotFound(new { Mensagem = ex.Message }); }
        catch (InvalidOperationException ex) { return Conflict(new { Mensagem = ex.Message }); }
	   catch (Exception ex) { return Problem(ex.Message); }
       }
       
    [HttpDelete("{categoriaId:int}")]
    public async Task<IActionResult> Remover(int eventoId, int categoriaId)
    {
        try
        {
            await _service.Remover(eventoId, categoriaId);
            return Ok(new
            {
                Mensagem = $"Categoria {categoriaId} desvinculada do evento {eventoId}"
            });
        }
        catch (KeyNotFoundException ex) { return NotFound(new { Mensagem = ex.Message }); }
        catch (InvalidOperationException ex) { return Conflict(new { Mensagem = ex.Message }); }
        catch (Exception ex) { return Problem(ex.Message); }
    }
   }
}
