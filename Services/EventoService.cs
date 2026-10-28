using AutoMapper;
using AutoMapper.QueryableExtensions;
using Bushido.Data;
using Bushido.Dtos;
using Bushido.Dtos.Responses;
using Bushido.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bushido.Services
{
    public class EventoService(BushidoDbContext context, IMapper mapper)
    {
        private readonly BushidoDbContext _context = context;
        private readonly IMapper _mapper = mapper;

        public async Task<ICollection<EventoResponseDto>> FindAll()
            => await _context.Eventos
                .OrderBy(x => x.DataInicio)
                .ProjectTo<EventoResponseDto>(_mapper.ConfigurationProvider)
                .ToListAsync();

        public async Task<EventoResponseDto?> FindById(int id)
            => await _context.Eventos
                .ProjectTo<EventoResponseDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(x => x.Id == id);

        public async Task<Evento> Create(EventoDto data)
        {
            if (data.DataTermino < data.DataInicio)
                throw new InvalidOperationException("Data de término não pode ser anterior à de início");

            var evento = _mapper.Map<Evento>(data);
            await _context.Eventos.AddAsync(evento);
            await _context.SaveChangesAsync();
            return evento;
        }

        public async Task<Evento> Update(int id, EventoUpdateDto data)
        {
            var evento = await _context.Eventos.FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new KeyNotFoundException($"Evento {id} não encontrado");

            if (data.DataTermino < data.DataInicio)
                throw new InvalidOperationException("Data de término não pode ser anterior à de início");

            _mapper.Map(data, evento);
            _context.Eventos.Update(evento);
            await _context.SaveChangesAsync();
            return evento;
        }

        public async Task Delete(int id)
        {
            var evento = await _context.Eventos
                .Include(x => x.EventoKohais)
                .Include(x => x.EventoVendas)
                .FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new KeyNotFoundException($"Evento {id} não encontrado");

            if (evento.EventoVendas.Count > 0)
                throw new InvalidOperationException(
                    $"Evento possui {evento.EventoVendas.Count} venda(s) vinculada(s)");

            _context.Eventos.Remove(evento);
            await _context.SaveChangesAsync();
        }


        public async Task Inscrever(int eventoId, int kohaiId)
        {
            var evento = await _context.Eventos.FirstOrDefaultAsync(x => x.Id == eventoId)
                ?? throw new KeyNotFoundException($"Evento {eventoId} não encontrado");

            var kohai = await _context.Kohais.FirstOrDefaultAsync(x => x.Id == kohaiId)
                ?? throw new KeyNotFoundException($"Kohai {kohaiId} não encontrado");

            var jaInscrito = await _context.EventoKohais
                .AnyAsync(x => x.EventoId == eventoId && x.KohaiId == kohaiId);

            if (jaInscrito)
                throw new InvalidOperationException($"Kohai '{kohai.Nome}' já está inscrito neste evento");

            await _context.EventoKohais.AddAsync(new EventoKohai
            {
                EventoId = evento.Id,
                KohaiId = kohai.Id
            });

            await _context.SaveChangesAsync();
        }

        public async Task Desinscrever(int eventoId, int kohaiId)
        {
            var vinculo = await _context.EventoKohais
                .FirstOrDefaultAsync(x => x.EventoId == eventoId && x.KohaiId == kohaiId)
                ?? throw new KeyNotFoundException("Inscrição não encontrada");

            _context.EventoKohais.Remove(vinculo);
            await _context.SaveChangesAsync();
        }

        public async Task<ICollection<KohaiResponseDto>> ListarInscritos(int eventoId)
            => await _context.EventoKohais
                .Where(x => x.EventoId == eventoId)
                .Select(x => x.Kohai)
                .ProjectTo<KohaiResponseDto>(_mapper.ConfigurationProvider)
                .ToListAsync();
    }
}
