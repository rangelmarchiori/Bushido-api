using Bushido.Dtos;
using Bushido.Dtos.Responses;
using Bushido.Services;
using Microsoft.AspNetCore.Mvc;

namespace Bushido.Controllers
{
    [ApiController]
    [Route("categorias")]
    public class CategoriaController(CategoriaService service) : ControllerBase
    {
        private readonly CategoriaService _service = service;

        [HttpGet]
        [ProducesResponseType(typeof(ICollection<CategoriaResponseDto>), StatusCodes.Status200OK)]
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
                var categoria = await _service.FindById(id);
                if (categoria is null)
                    return NotFound(new { Mensagem = $"Categoria {id} não encontrada" });
                return Ok(categoria);
            }
            catch (Exception ex) { return Problem(ex.Message); }
        }

        [HttpPost]
        public async Task<IActionResult> Create(CategoriaDto data)
        {
            try
            {
                var criada = await _service.Create(data);
                return CreatedAtAction(nameof(FindById), new { id = criada.Id },
                    new { Mensagem = "Categoria cadastrada com sucesso", Id = criada.Id });
            }
            catch (Exception ex) { return Problem(ex.Message); }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CategoriaUpdateDto data)
        {
            try
            {
                await _service.Update(id, data);
                return Ok(new { Mensagem = $"Categoria {id} atualizada com sucesso" });
            }
            catch (Exception ex) when (ex.Message.Contains("não encontrada"))
            {
                return NotFound(new { Mensagem = ex.Message });
            }
            catch (Exception ex) { return Problem(ex.Message); }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _service.Delete(id);
                return Ok(new { Mensagem = $"Categoria {id} excluída com sucesso" });
            }
            catch (Exception ex) when (ex.Message.Contains("não encontrada"))
            {
                return NotFound(new { Mensagem = ex.Message });
            }
            catch (Exception ex) when (ex.Message.Contains("vinculados"))
            {
                return Conflict(new { Mensagem = ex.Message });
            }
            catch (Exception ex) { return Problem(ex.Message); }
        }
    }
}
