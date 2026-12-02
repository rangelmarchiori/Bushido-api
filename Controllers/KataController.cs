using Bushido.Dtos;
using Bushido.Dtos.Responses;
using Bushido.Services;
using Microsoft.AspNetCore.Mvc;

namespace Bushido.Controllers
{
    [ApiController]
    [Route("katas")]
    public class KataController(KataService service) : ControllerBase
    {
        private readonly KataService _service = service;

        [HttpGet]
        public async Task<IActionResult> FindAll()
        {
            try { return Ok(await _service.FindAll()); }
            catch (Exception ex) { return Problem(ex.Message); }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> FindById(int id)
        {
            try
            {
                var kata = await _service.FindById(id);
                if (kata is null) return NotFound(new { Mensagem = $"Kata {id} não encontrado" });
                return Ok(kata);
            }
            catch (Exception ex) { return Problem(ex.Message); }
        }


        [HttpPost]
        public async Task<IActionResult> Create(KataDto data)
        {
            try
            {
                var criado = await _service.Create(data);
                return CreatedAtAction(nameof(FindById), new { id = criado.Id },
                    new { Mensagem = "Kata cadastrado com sucesso", Id = criado.Id });
            }
            catch (Exception ex) { return Problem(ex.Message); }
        }

[HttpPost("evento/{eventoId}/categoria/{categoriaId}/gerar")]
public async Task<IActionResult> GerarChave(int eventoId, int categoriaId, [FromQuery] string chave)
{
    try
    {
        var kata = await _service.GerarChave(eventoId, categoriaId, chave);
        return Ok(new { Mensagem = "Chave de kata gerada com sucesso", kata.Id, kata.Chave });
    }
    catch (KeyNotFoundException ex) { return NotFound(new { Mensagem = ex.Message }); }
    catch (InvalidOperationException ex) { return Conflict(new { Mensagem = ex.Message }); }
    catch (Exception ex) { return Problem(ex.Message); }
}

[HttpDelete("{id}/chave")]
public async Task<IActionResult> LimparChave(int id)
{
    try
    {
        await _service.LimparChave(id);
        return Ok(new { Mensagem = "Chave removida; pode gerar novamente" });
    }
    catch (KeyNotFoundException ex) { return NotFound(new { Mensagem = ex.Message }); }
    catch (InvalidOperationException ex) { return Conflict(new { Mensagem = ex.Message }); }
    catch (Exception ex) { return Problem(ex.Message); }
}
    }
}
