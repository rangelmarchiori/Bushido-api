using Bushido.Dtos;
using Bushido.Dtos.Responses;
using Bushido.Services;
using Microsoft.AspNetCore.Mvc;

namespace Bushido.Controllers
{
    [ApiController]
    [Route("vendas")]
    public class VendaController(VendaService service) : ControllerBase
    {
        private readonly VendaService _service = service;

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
                var venda = await _service.FindById(id);
                if (venda is null) return NotFound(new { Mensagem = $"Venda {id} não encontrada" });
                return Ok(venda);
            }
            catch (Exception ex) { return Problem(ex.Message); }
        }

        [HttpPost]
        public async Task<IActionResult> Create(VendaDto data)
        {
            try
            {
                var criada = await _service.Create(data);
                return CreatedAtAction(nameof(FindById), new { id = criada.Id },
                    new { Mensagem = "Venda registrada com sucesso", Id = criada.Id, criada.NumeroPedido });
            }
            catch (Exception ex) when (ex.Message.Contains("não encontrado") || ex.Message.Contains("pelo menos"))
            {
                return BadRequest(new { Mensagem = ex.Message });
            }
            catch (Exception ex) { return Problem(ex.Message); }
        }

        [HttpPost("{id}/pagamentos")]
        public async Task<IActionResult> AddPagamento(int id, PagamentoDto data)
        {
            try
            {
                var pagamento = await _service.AddPagamento(id, data);
                return Ok(new { Mensagem = "Pagamento lançado com sucesso", Id = pagamento.Id });
            }
            catch (Exception ex) when (ex.Message.Contains("não encontrada"))
            {
                return NotFound(new { Mensagem = ex.Message });
            }
            catch (Exception ex) when (ex.Message.Contains("saldo"))
            {
                return BadRequest(new { Mensagem = ex.Message });
            }
            catch (Exception ex) { return Problem(ex.Message); }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _service.Delete(id);
                return Ok(new { Mensagem = $"Venda {id} excluída com sucesso" });
            }
            catch (Exception ex) when (ex.Message.Contains("não encontrada"))
            {
                return NotFound(new { Mensagem = ex.Message });
            }
            catch (Exception ex) when (ex.Message.Contains("confirmados"))
            {
                return Conflict(new { Mensagem = ex.Message });
            }
            catch (Exception ex) { return Problem(ex.Message); }
        }
    }
}
