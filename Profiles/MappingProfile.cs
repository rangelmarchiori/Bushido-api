using AutoMapper;
using Bushido.Dtos;
using Bushido.Dtos.Responses;
using Bushido.Entities;

namespace Bushido.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {

	    CreateMap<Sexo, string>().ConvertUsing(s => s == null ? "" : s.Nome);

	    CreateMap<Categoria, CategoriaResponseDto>()
		.ForMember(d => d.SexoBiologico, o => o.MapFrom(s => s.Sexo));
	    CreateMap<Evento, EventoResponseDto>()
		.ForMember(d => d.TotalKohais, o => o.MapFrom(s => s.EventoKohais.Count));

            CreateMap<DateTime, DateOnly>().ConvertUsing(d => DateOnly.FromDateTime(d));
            CreateMap<DateOnly, DateTime>().ConvertUsing(d => d.ToDateTime(TimeOnly.MinValue));
            CreateMap<DateTime?, DateOnly?>().ConvertUsing(d => d.HasValue ? DateOnly.FromDateTime(d.Value) : null);
            CreateMap<DateOnly?, DateTime?>().ConvertUsing(d => d.HasValue ? d.Value.ToDateTime(TimeOnly.MinValue) : null);

            CreateMap<Sexo, SexoDto>();
            CreateMap<Kohai, KohaiResponseDto>();

	    CreateMap<InscricaoCategoria, InscricaoResponseDto>()
		.ForMember(d => d.Categoria, o => o.MapFrom(s => s.CategoriaEvento.Categoria.Nome))
		.ForMember(d => d.Faixa,     o => o.MapFrom(s => s.EventoKohai.Kohai.Faixa))
		.ForMember(d => d.Idade,     o => o.MapFrom(s =>
							    DateTime.Today.Year - s.EventoKohai.Kohai.DataNascimento.Year))
		.ForMember(d => d.SexoId,    o => o.Ignore());

            CreateMap<KohaiDto, Kohai>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Sexo, o => o.Ignore())
                .ForMember(d => d.SexoId,o => o.Ignore())
                .ForMember(d => d.Categoria, o => o.Ignore())
                .ForMember(d => d.CategoriaId, o => o.Ignore())
                .ForMember(d => d.EventoKohais, o => o.Ignore())
                .ForMember(d => d.Vendas, o => o.Ignore());

            CreateMap<CategoriaCreateDto, Categoria>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Sexo,o => o.Ignore())  
                .ForMember(d => d.CategoriaEventos, o => o.Ignore())
                .ForMember(d => d.Kumites,o => o.Ignore())
                .ForMember(d => d.ChavesKata, o => o.Ignore());

            CreateMap<CategoriaUpdateDto, Categoria>()
                .ForMember(d => d.Id,o => o.Ignore())
                .ForMember(d => d.Sexo, o => o.Ignore())
                .ForMember(d => d.CategoriaEventos, o => o.Ignore())
                .ForMember(d => d.Kumites, o => o.Ignore())
                .ForMember(d => d.ChavesKata, o => o.Ignore());

            CreateMap<EventoDto, Evento>()
                .ForMember(d => d.Id,o => o.Ignore())
                .ForMember(d => d.EventoKohais,o => o.Ignore())
                .ForMember(d => d.CategoriaEventos, o => o.Ignore())
                .ForMember(d => d.Kumites,o => o.Ignore())
                .ForMember(d => d.ChavesKata, o => o.Ignore())
                .ForMember(d => d.EventoVendas,o => o.Ignore());

            CreateMap<EventoUpdateDto, Evento>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.EventoKohais,   o => o.Ignore())
                .ForMember(d => d.CategoriaEventos, o => o.Ignore())
                .ForMember(d => d.Kumites,o => o.Ignore())
                .ForMember(d => d.ChavesKata,o => o.Ignore())
                .ForMember(d => d.EventoVendas, o => o.Ignore());

            CreateMap<KumiteDto, Kumite>()
                .ForMember(d => d.Id,       o => o.Ignore())
                .ForMember(d => d.GeradaEm, o => o.Ignore())  
                .ForMember(d => d.Evento,   o => o.Ignore())
                .ForMember(d => d.Categoria, o => o.Ignore())
                .ForMember(d => d.Lutas,    o => o.Ignore());
        }
    }
}
