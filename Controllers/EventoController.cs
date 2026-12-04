using Bushido.Dtos;
using Bushido.Dtos.Responses;
using Bushido.Services;
using Microsoft.AspNetCore.Mvc;

namespace Bushido.Controllers
{
    [ApiController]
    [Route("eventos")]
    public class EventoController : ControllerBase
    {
        private readonly EventoService _service;

        public EventoController(EventoService service)
            => _service = service;

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _service.FindAll());

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            try { return Ok(await _service.FindById(id)); }
            catch (KeyNotFoundException ex) { return NotFound(new MensagemDto(ex.Message)); }
        }

        [HttpPost]
        public async Task<IActionResult> Create(EventoDto dto)
        {
            try
            {
                var criado = await _service.Create(dto);
                return CreatedAtAction(nameof(GetById), new { id = criado.Id }, criado);
            }
            catch (InvalidOperationException ex) { return Conflict(new MensagemDto(ex.Message)); }
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, EventoUpdateDto dto)
        {
            try { return Ok(await _service.Update(id, dto)); }
            catch (KeyNotFoundException ex) { return NotFound(new MensagemDto(ex.Message)); }
            catch (InvalidOperationException ex) { return Conflict(new MensagemDto(ex.Message)); }
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _service.Delete(id);
                return Ok(new MensagemDto($"Evento {id} excluído."));
            }
            catch (KeyNotFoundException ex) { return NotFound(new MensagemDto(ex.Message)); }
            catch (InvalidOperationException ex) { return Conflict(new MensagemDto(ex.Message)); }
        }

        
        [HttpGet("{id:int}/kohais")]
        public async Task<IActionResult> ListarInscritos(int id)
        {
            try { return Ok(await _service.ListarInscritos(id)); }
            catch (KeyNotFoundException ex) { return NotFound(new MensagemDto(ex.Message)); }
        }
    }
}

