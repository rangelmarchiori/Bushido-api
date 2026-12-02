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
	    CreateMap<Sexo, SexoResponseDto>();
            CreateMap<Kohai, KohaiResponseDto>()
                .ForMember(d => d.CategoriaNome,
			   o => o.MapFrom(s => s.Categoria.Nome));   

            CreateMap<KohaiDto, Kohai>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Sexo, o => o.Ignore())
                .ForMember(d => d.SexoId, o => o.Ignore())
                .ForMember(d => d.Categoria, o => o.Ignore())
                .ForMember(d => d.EventoKohais, o => o.Ignore())
                .ForMember(d => d.Vendas, o => o.Ignore());

            CreateMap<KohaiUpdateDto, Kohai>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Sexo, o => o.Ignore())
                .ForMember(d => d.SexoId, o => o.Ignore())
                .ForMember(d => d.Categoria, o => o.Ignore())
                .ForMember(d => d.EventoKohais, o => o.Ignore())
                .ForMember(d => d.Vendas, o => o.Ignore())
		.ForMember(d => d.CategoriaId,
			   o => o.Condition(s => s.CategoriaId.HasValue));

      
            CreateMap<Categoria, CategoriaResponseDto>()
                .ForMember(d => d.SexoBiologico, o => o.MapFrom(s => s.Sexo.Nome));

            CreateMap<CategoriaCreateDto, Categoria>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Sexo, o => o.Ignore())
                .ForMember(d => d.Katas, o => o.Ignore())
                .ForMember(d => d.Kumites, o => o.Ignore());

            CreateMap<CategoriaUpdateDto, Categoria>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Sexo, o => o.Ignore())
                .ForMember(d => d.Katas, o => o.Ignore())
                .ForMember(d => d.Kumites, o => o.Ignore());

    
            CreateMap<Evento, EventoResponseDto>()
                .ForMember(d => d.TotalKohais, o => o.MapFrom(s => s.EventoKohais.Count));

            CreateMap<EventoDto, Evento>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.EventoKohais, o => o.Ignore())
                .ForMember(d => d.CategoriaEventos, o => o.Ignore())
                .ForMember(d => d.Vendas, o => o.Ignore());
            CreateMap<Kumite, KumiteResponseDto>()
                .ForMember(d => d.EventoNome,     o => o.MapFrom(s => s.Evento.Nome))
                .ForMember(d => d.CategoriaNome,  o => o.MapFrom(s => s.Categoria.Nome))
                .ForMember(d => d.Kohai1Nome,     o => o.MapFrom(s => s.Kohai1.Nome))
                .ForMember(d => d.Kohai2Nome,     o => o.MapFrom(s => s.Kohai2.Nome))
                .ForMember(d => d.VencedorNome,   o => o.MapFrom(s => s.Vencedor.Nome));

            CreateMap<KumiteDto, Kumite>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Evento, o => o.Ignore())
                .ForMember(d => d.Categoria, o => o.Ignore())
                .ForMember(d => d.Kohai1, o => o.Ignore())
                .ForMember(d => d.Kohai2, o => o.Ignore())
                .ForMember(d => d.Vencedor, o => o.Ignore());

            CreateMap<Kata, KataResponseDto>()
                .ForMember(d => d.EventoNome,    o => o.MapFrom(s => s.Evento.Nome))
                .ForMember(d => d.CategoriaNome, o => o.MapFrom(s => s.Categoria.Nome));

            CreateMap<KataDto, Kata>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Evento, o => o.Ignore())
                .ForMember(d => d.Categoria, o => o.Ignore());

            CreateMap<KataUpdateDto, Kata>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Evento, o => o.Ignore())
                .ForMember(d => d.Categoria, o => o.Ignore());

            CreateMap<Venda, VendaResponseDto>()
                .ForMember(d => d.KohaiNome, o => o.MapFrom(s => s.Kohai.Nome))
                .ForMember(d => d.Total,
                    o => o.MapFrom(s => s.EventoVendas.Sum(x => (decimal?)x.Total) ?? 0))
                .ForMember(d => d.TotalPago,
                    o => o.MapFrom(s =>
                        s.Pagamentos.Where(p => p.Pago)
                                    .Sum(p => (decimal?)p.ValorPagar) ?? 0))
                .ForMember(d => d.Itens, o => o.MapFrom(s => s.EventoVendas))
                .ForMember(d => d.Pagamentos, o => o.MapFrom(s => s.Pagamentos));

            CreateMap<EventoVenda, ItemVendaResponseDto>()
                .ForMember(d => d.EventoNome, o => o.MapFrom(s => s.Evento.Nome));

            CreateMap<Pagamento, PagamentoResponseDto>();

            CreateMap<PagamentoDto, Pagamento>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Venda, o => o.Ignore());
        }
    }
}
