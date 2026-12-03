using AutoMapper;
using AutoMapper.QueryableExtensions;
using Bushido.Data;
using Bushido.Dtos;
using Bushido.Dtos.Responses;
using Bushido.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bushido.Controllers
{
    [ApiController]
    [Route("pagamentos")]
    public class PagamentoController(BushidoDbContext context, VendaService vendaService, IMapper mapper)
        : ControllerBase
    {
        private readonly BushidoDbContext _context = context;
        private readonly VendaService _vendaService = vendaService;
        private readonly IMapper _mapper = mapper;

        [HttpGet]
        public async Task<IActionResult> FindAll()
        {
            try
            {
                var lista = await _context.Pagamentos
                    .OrderBy(x => x.VencimentoPagamento)
                    .ProjectTo<PagamentoResponseDto>(_mapper.ConfigurationProvider)
                    .ToListAsync();
                return Ok(lista);
            }
            catch (Exception ex) { return Problem(ex.Message); }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> FindById(int id)
        {
            try
            {
                var pagamento = await _context.Pagamentos
                    .ProjectTo<PagamentoResponseDto>(_mapper.ConfigurationProvider)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (pagamento is null) return NotFound(new { Mensagem = $"Pagamento {id} não encontrado" });
                return Ok(pagamento);
            }
            catch (Exception ex) { return Problem(ex.Message); }
        }

        [HttpGet("pendentes")]
        public async Task<IActionResult> Pendentes()
        {
            try
            {
                var lista = await _context.Pagamentos
                    .Where(x => !x.Pago)
                    .OrderBy(x => x.VencimentoPagamento)
                    .ProjectTo<PagamentoResponseDto>(_mapper.ConfigurationProvider)
                    .ToListAsync();
                return Ok(lista);
            }
            catch (Exception ex) { return Problem(ex.Message); }
        }

        [HttpPut("{id}/confirmar")]
        public async Task<IActionResult> Confirmar(int id)
        {
            try
            {
                await _vendaService.ConfirmarPagamento(id);
                return Ok(new { Mensagem = $"Pagamento {id} confirmado com sucesso" });
            }
            catch (Exception ex) when (ex.Message.Contains("não encontrado"))
            {
                return NotFound(new { Mensagem = ex.Message });
            }
            catch (Exception ex) when (ex.Message.Contains("já confirmado"))
            {
                return Conflict(new { Mensagem = ex.Message });
            }
            catch (Exception ex) { return Problem(ex.Message); }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var pagamento = await _context.Pagamentos.FirstOrDefaultAsync(x => x.Id == id);
                if (pagamento is null) return NotFound(new { Mensagem = $"Pagamento {id} não encontrado" });

                if (pagamento.Pago)
                    return Conflict(new { Mensagem = "Não é possível excluir pagamento já confirmado" });

                _context.Pagamentos.Remove(pagamento);
                await _context.SaveChangesAsync();
                return Ok(new { Mensagem = $"Pagamento {id} excluído com sucesso" });
            }
            catch (Exception ex) { return Problem(ex.Message); }
        }
    }
}
