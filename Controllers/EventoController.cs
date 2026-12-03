using Bushido.Dtos;
using Bushido.Dtos.Responses;
using Bushido.Services;
using Microsoft.AspNetCore.Mvc;

namespace Bushido.Controllers
{
    [ApiController]
    [Route("eventos")]
    public class EventoController(EventoService service) : ControllerBase
    {
        private readonly EventoService _service = service;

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
                var evento = await _service.FindById(id);
                if (evento is null) return NotFound(new { Mensagem = $"Evento {id} não encontrado" });
                return Ok(evento);
            }
            catch (Exception ex) { return Problem(ex.Message); }
        }

        [HttpPost]
        public async Task<IActionResult> Create(EventoDto data)
        {
            try
            {
                var criado = await _service.Create(data);
                return CreatedAtAction(nameof(FindById), new { id = criado.Id },
                    new { Mensagem = "Evento cadastrado com sucesso", Id = criado.Id });
            }
            catch (InvalidOperationException ex) { return BadRequest(new { Mensagem = ex.Message }); }
            catch (Exception ex) { return Problem(ex.Message); }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, EventoUpdateDto data)
        {
            try
            {
                await _service.Update(id, data);
                return Ok(new { Mensagem = $"Evento {id} atualizado com sucesso" });
            }
            catch (KeyNotFoundException ex) { return NotFound(new { Mensagem = ex.Message }); }
            catch (InvalidOperationException ex) { return BadRequest(new { Mensagem = ex.Message }); }
            catch (Exception ex) { return Problem(ex.Message); }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _service.Delete(id);
                return Ok(new { Mensagem = $"Evento {id} excluído com sucesso" });
            }
            catch (KeyNotFoundException ex) { return NotFound(new { Mensagem = ex.Message }); }
            catch (InvalidOperationException ex) { return Conflict(new { Mensagem = ex.Message }); }
            catch (Exception ex) { return Problem(ex.Message); }
        }

        [HttpPost("{id}/kohais/{kohaiId}")]
        public async Task<IActionResult> Inscrever(int id, int kohaiId)
        {
            try
            {
                await _service.Inscrever(id, kohaiId);
                return Ok(new { Mensagem = $"Kohai {kohaiId} inscrito no evento {id}" });
            }
            catch (KeyNotFoundException ex) { return NotFound(new { Mensagem = ex.Message }); }
            catch (InvalidOperationException ex) { return Conflict(new { Mensagem = ex.Message }); }
            catch (Exception ex) { return Problem(ex.Message); }
        }

        [HttpDelete("{id}/kohais/{kohaiId}")]
        public async Task<IActionResult> Desinscrever(int id, int kohaiId)
        {
            try
            {
                await _service.Desinscrever(id, kohaiId);
                return Ok(new { Mensagem = "Inscrição removida com sucesso" });
            }
            catch (KeyNotFoundException ex) { return NotFound(new { Mensagem = ex.Message }); }
            catch (Exception ex) { return Problem(ex.Message); }
        }
	[HttpGet("{id:int}/kohais")]
	public async Task<IActionResult> ListarInscritos(int id)
	{
	    var lista = await _context.EventoKohais.AsNoTracking()
		.Where(ek => ek.EventoId == id)
		.Select(ek => new EventoKohaiResponseDto
		{
            KohaiId = ek.KohaiId,
            Identificacao = ek.Identificacao,
            Status = ek.Status,
            Nome = ek.Kohai.Nome,
            Dojo = ek.Kohai.Dojo,
            Categorias = ek.Inscricoes.Select(i => new InscricaoResumoDto
            {
                Id = i.Id,
                CategoriaId = i.CategoriaId,
                Nome = i.CategoriaEvento.Categoria.Nome
            }).ToList()
		})
		.ToListAsync();

	    return Ok(lista);
	}

    }
}
