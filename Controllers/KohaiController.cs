using Bushido.Dtos;
using Bushido.Dtos.Responses;
using Bushido.Services;
using Microsoft.AspNetCore.Mvc;

namespace Bushido.Controllers
{
    [ApiController]
    [Route("kohais")]
    public class KohaiController : ControllerBase
    {
        private readonly KohaiService _service;

        public KohaiController(KohaiService service) => _service = service;

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _service.GetAll());

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                return Ok(await _service.GetById(id));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new MensagemDto(ex.Message));
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create(KohaiDto dto)
        {
            try
            {
                var criado = await _service.Create(dto);
                return CreatedAtAction(nameof(GetById),
                    new { id = criado.Id }, criado);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new MensagemDto(ex.Message));
            }
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, KohaiDto dto)
        {
            try
            {
                return Ok(await _service.Update(id, dto));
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

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _service.Delete(id);
                return Ok(new MensagemDto($"Kohai {id} excluído."));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new MensagemDto(ex.Message));
            }
        }
    }
}
