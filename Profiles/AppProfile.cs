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

	    CreateMap<Categoria, CategoriaDto>()
		.ForMember(d => d.SexoBiologico, o => o.MapFrom(s => s.Sexo.Nome));

	    CreateMap<CategoriaCreateDto, Categoria>()
		.ForMember(d => d.Sexo, o => o.Ignore())
		.ForMember(d => d.SexoId, o => o.MapFrom(s => s.SexoId));

	    CreateMap<CategoriaUpdateDto, Categoria>()
		.ForMember(d => d.Sexo, o => o.Ignore());

	    CreateMap<PagamentoDto, Pagamento>();

	    CreateMap<Venda, VendaResponseDto>()
		.ForMember(d => d.KohaiNome,
			   o => o.MapFrom(s => s.Kohai != null ? s.Kohai.Nome : null))
		.ForMember(d => d.Total,
			   o => o.MapFrom(s => s.EventoVendas.Sum(x => (decimal?)x.Total) ?? 0))
		.ForMember(d => d.TotalPago,
			   o => o.MapFrom(s => s.Pagamentos.Where(p => p.Pago).Sum(p => (decimal?)p.ValorPagar) ?? 0))
		.ForMember(d => d.Itens, o => o.MapFrom(s => s.EventoVendas))
		.ForMember(d => d.Pagamentos, o => o.MapFrom(s => s.Pagamentos));

	    CreateMap<EventoVenda, ItemVendaResponseDto>()
		.ForMember(d => d.EventoNome,
			   o => o.MapFrom(s => s.Evento != null ? s.Evento.Nome : null));

	    CreateMap<Pagamento, PagamentoResponseDto>();

	    CreateMap<KataDto, Kata>();
	    CreateMap<KataUpdateDto, Kata>();

	    CreateMap<Kata, KataResponseDto>()
		.ForMember(d => d.EventoNome,
			   o => o.MapFrom(s => s.Evento != null ? s.Evento.Nome : null))
		.ForMember(d => d.CategoriaNome,
			   o => o.MapFrom(s => s.Categoria != null ? s.Categoria.Nome : null));
	    CreateMap<KumiteDto, Kumite>();

	    CreateMap<Kumite, KumiteResponseDto>()
		.ForMember(d => d.EventoNome,
			   o => o.MapFrom(s => s.Evento != null ? s.Evento.Nome : null))
		.ForMember(d => d.CategoriaNome,
			   o => o.MapFrom(s => s.Categoria != null ? s.Categoria.Nome : null))
		.ForMember(d => d.Kohai1Nome,
			   o => o.MapFrom(s => s.Kohai1 != null ? s.Kohai1.Nome : null))
		.ForMember(d => d.Kohai2Nome,
			   o => o.MapFrom(s => s.Kohai2 != null ? s.Kohai2.Nome : null))
		.ForMember(d => d.VencedorNome,
			   o => o.MapFrom(s => s.Vencedor != null ? s.Vencedor.Nome : null));
        }
    }
}
