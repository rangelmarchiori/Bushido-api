using Bushido.Data;
using Bushido.Dtos;
using Bushido.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bushido.Controllers
{
    [Route("kohais")]
    [ApiController]
    public class KohaiController : ControllerBase
    {
        private readonly BushidoDbContext _context;
        private readonly KohaiService _service;

        public KohaiController(BushidoDbContext context, KohaiService service)
        {
            _context = context;
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            try { return Ok(await _service.FindAll()); }
            catch (Exception ex) { return Problem(ex.Message); }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var kohai = await _service.FindById(id);
            return kohai is null
                ? NotFound(new { Mensagem = $"Kohai {id} não encontrado" })
                : Ok(kohai);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] KohaiDto novoKohai)
        {
            try
            {
                var kohai = await _service.Create(novoKohai);
                return CreatedAtAction(nameof(GetById), new { id = kohai.Id }, kohai);
            }
            catch { return Problem("Ocorreram erros ao salvar o kohai"); }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] KohaiUpdateDto kohaiAtualizado)
        {
            try
            {
                await _service.Update(id, kohaiAtualizado);
                return NoContent();
            }
            catch { return Problem("Ocorreram erros ao atualizar o kohai"); }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
	    {
		var existente = await _context.Kohais
		    .Include(x => x.Vendas)
		    .Include(x => x.EventoKohais)
		    .FirstOrDefaultAsync(x => x.Id == id);

		if (existente is null)
		    return NotFound(new { Mensagem = $"Kohai {id} não encontrado" });

		if (existente.Vendas.Count > 0)
		    return Conflict(new
		    {
			Mensagem = $"Não é possível excluir: o kohai"
		    });

		if (existente.EventoKohais.Count > 0)
		    return Conflict(new
		    {
			Mensagem = $"Não é possível excluir: o kohai está inscrito  evento(s)"
		    });

		_context.Kohais.Remove(existente);
		await _context.SaveChangesAsync();

		return NoContent();   
	    }
	    catch (DbUpdateException ex)
	    {
		return Problem(
		    detail: ex.InnerException?.Message,
		    title: "Erro ao excluir kohai",
		    statusCode: StatusCodes.Status500InternalServerError);
	    }
        }





	[HttpPut("{id:int}/categoria/{categoriaId:int}")]
	public async Task<IActionResult> VincularCategoria(
	    int id, int categoriaId, [FromQuery] bool forcar = false)
	{
	    try
	    {
		var kohai = await _service.VincularCategoria(id, categoriaId, forcar);

		return Ok(new
		{
		    Mensagem = $"Atleta {kohai.Nome} vinculado à categoria {categoriaId}",
		    kohai.Id,
		    kohai.Nome,
		    CategoriaId = kohai.CategoriaId,
		    kohai.Faixa,
		    kohai.Peso,
		    Forcado = forcar
		});
	    }
	    catch (KeyNotFoundException ex) { return NotFound(new { Mensagem = ex.Message }); }
	    catch (InvalidOperationException ex) { return Conflict(new { Mensagem = ex.Message }); }
	    catch (Exception ex) { return Problem(ex.Message); }
	}


	[HttpDelete("{id:int}/categoria")]
	public async Task<IActionResult> RemoverCategoria(int id)
	{
	    try
	    {
		await _service.RemoverCategoria(id);
		return Ok(new { Mensagem = $"Atleta {id} desvinculado da categoria" });
	    }
	    catch (KeyNotFoundException ex) { return NotFound(new { Mensagem = ex.Message }); }
	    catch (InvalidOperationException ex) { return Conflict(new { Mensagem = ex.Message }); }
	    catch (Exception ex) { return Problem(ex.Message); }
	}

	[HttpGet("categoria/{categoriaId:int}")]
	public async Task<IActionResult> FindByCategoria(int categoriaId)
	{
	    try { return Ok(await _service.FindByCategoria(categoriaId)); }
	    catch (KeyNotFoundException ex) { return NotFound(new { Mensagem = ex.Message }); }
	    catch (Exception ex) { return Problem(ex.Message); }
	}

    }
}
