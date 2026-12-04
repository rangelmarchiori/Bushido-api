using AutoMapper;
using AutoMapper.QueryableExtensions;
using Bushido.Data;
using Bushido.Dtos;
using Bushido.Dtos.Responses;
using Bushido.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bushido.Services
{
    public class EventoService
    {
        private readonly BushidoDbContext _context;
        private readonly IMapper _mapper;

        public EventoService(BushidoDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ICollection<EventoResponseDto>> FindAll()
            => await _context.Eventos.AsNoTracking()
                .OrderBy(x => x.DataInicio)
                .ProjectTo<EventoResponseDto>(_mapper.ConfigurationProvider)
                .ToListAsync();

        public async Task<EventoResponseDto> FindById(int id)
            => await _context.Eventos.AsNoTracking()
                .Where(x => x.Id == id)
                .ProjectTo<EventoResponseDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync()
                ?? throw new KeyNotFoundException($"Evento {id} não encontrado.");

        public async Task<EventoResponseDto> Create(EventoDto data)
        {
            if (data.DataTermino < data.DataInicio)
                throw new InvalidOperationException(
                    "Data de término não pode ser anterior à de início.");

            var evento = _mapper.Map<Evento>(data);
            await _context.Eventos.AddAsync(evento);
            await _context.SaveChangesAsync();

            return await FindById(evento.Id); 
        }

        public async Task<EventoResponseDto> Update(int id, EventoUpdateDto data)
        {
            var evento = await _context.Eventos.FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new KeyNotFoundException($"Evento {id} não encontrado.");

            if (data.DataTermino < data.DataInicio)
                throw new InvalidOperationException(
                    "Data de término não pode ser anterior à de início.");

            _mapper.Map(data, evento);
            await _context.SaveChangesAsync();

            return await FindById(evento.Id);
        }

        
        public async Task<ICollection<EventoKohaiResponseDto>> ListarInscritos(int eventoId)
        {
            if (!await _context.Eventos.AnyAsync(e => e.Id == eventoId))
                throw new KeyNotFoundException($"Evento {eventoId} não encontrado.");

            return await _context.EventoKohais.AsNoTracking()
                .Where(x => x.EventoId == eventoId)
                .OrderBy(x => x.Kohai.Nome)
                .Select(x => new EventoKohaiResponseDto
                {
                    KohaiId = x.KohaiId,
                    Identificacao = x.Identificacao,
                    Status = x.Status,
                    Nome = x.Kohai.Nome,
                    Dojo = x.Kohai.Dojo,
                    Categorias = x.Inscricoes
                        .Select(i => new InscricaoResumoDto
                        {
                            Id = i.Id,
                            CategoriaId = i.CategoriaId,
                            Nome = i.CategoriaEvento.Categoria.Nome
                        }).ToList()
                })
                .ToListAsync();
        }

        public async Task Delete(int id)
        {
            if (!await _context.Eventos.AnyAsync(e => e.Id == id))
                throw new KeyNotFoundException($"Evento {id} não encontrado.");

            if (await _context.EventoVendas.AnyAsync(v => v.EventoId == id))
                throw new InvalidOperationException(
                    "Evento possui venda(s) vinculada(s). Exclua as vendas primeiro.");

            await using var tx = await _context.Database.BeginTransactionAsync();
	    

            await _context.Database.ExecuteSqlInterpolatedAsync($"""
                DELETE n FROM nota_kata n
                JOIN apresentacao_kata a ON a.id = n.apresentacao_fk
                JOIN luta_kata l ON l.id = a.luta_kata_fk
                JOIN chave_kata c ON c.id = l.chave_kata_fk
                WHERE c.evento_fk = {id}
                """);

            await _context.Database.ExecuteSqlInterpolatedAsync($"""
                DELETE a FROM apresentacao_kata a
                JOIN luta_kata l ON l.id = a.luta_kata_fk
                JOIN chave_kata c ON c.id = l.chave_kata_fk
                WHERE c.evento_fk = {id}
                """);

            await _context.Database.ExecuteSqlInterpolatedAsync($"""
                DELETE l FROM luta_kata l
                JOIN chave_kata c ON c.id = l.chave_kata_fk
                WHERE c.evento_fk = {id}
                """);

            await _context.Database.ExecuteSqlInterpolatedAsync($"""
                DELETE FROM chave_kata WHERE evento_fk = {id}
                """);


            await _context.Database.ExecuteSqlInterpolatedAsync($"""
                DELETE l FROM luta_kumite l
                JOIN kumites k ON k.id = l.kumite_fk
                WHERE k.evento_fk = {id}
                """);

            await _context.Database.ExecuteSqlInterpolatedAsync($"""
                DELETE FROM kumites WHERE evento_fk = {id}
                """);

            await _context.Database.ExecuteSqlInterpolatedAsync($"""
                DELETE FROM inscricao_categoria WHERE evento_fk = {id}
                """);

            await _context.Database.ExecuteSqlInterpolatedAsync($"""
                DELETE FROM evento_kohai WHERE evento_fk = {id}
                """);

            await _context.Database.ExecuteSqlInterpolatedAsync($"""
                DELETE FROM categoria_evento WHERE evento_fk = {id}
                """);
	    await _context.Database.ExecuteSqlInterpolatedAsync(
		$"DELETE FROM katas WHERE evento_fk = {id}");

            await _context.Database.ExecuteSqlInterpolatedAsync($"""
                DELETE FROM eventos WHERE id = {id}
                """);

            await tx.CommitAsync();
        }
    }
}
								
