using AutoMapper;
using Bushido.Data;
using Bushido.Dtos;
using Bushido.Dtos.Responses;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bushido.Controllers
{
    [ApiController]
    [Route("sexos")]
    public class SexoController : ControllerBase
    {
        private readonly BushidoDbContext _context;
        private readonly IMapper _mapper;

        public SexoController(BushidoDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var lista = await _context.Sexos.AsNoTracking().ToListAsync();
            return Ok(_mapper.Map<List<SexoDto>>(lista));
        }
    }
}
