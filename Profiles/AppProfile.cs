using AutoMapper;
using Bushido.Dtos;
using Bushido.Dtos.Responses;
using Bushido.Entities;

namespace Bushido.Profiles
{
    public class AppProfile : Profile
    {
        public AppProfile()
        {

            CreateMap<KohaiDto, Kohai>();

            CreateMap<KohaiUpdateDto, Kohai>()
                .ForMember(d => d.CategoriaId,
                           o => o.Condition(s => s.CategoriaId.HasValue));

            CreateMap<Kohai, KohaiResponseDto>()
                .ForMember(d => d.CategoriaNome,
                           o => o.MapFrom(s => s.Categoria != null ? s.Categoria.Nome : null));


            CreateMap<EventoDto, Evento>();

            CreateMap<Evento, EventoResponseDto>()
                .ForMember(d => d.TotalKohais,
                           o => o.MapFrom(s => s.EventoKohais.Count));


            CreateMap<CategoriaDto, Categoria>();
            CreateMap<Categoria, CategoriaResponseDto>();
        }
    }
}
