using Api_AgViagem.Models.Dto;
using Api_AgViagem.Models.Entidades;
using AutoMapper;
using System.Runtime;

namespace Api_AgViagem.Mapping
{
    public class AutoMapperProfile:Profile
    {
        public AutoMapperProfile() 
        {
           
            CreateMap<Destino, DestinoDto>().ReverseMap();
            CreateMap<CriarDestinoDto, Destino>().ReverseMap();
            CreateMap<AtualizarDestinoDto, Destino>().ReverseMap();
            CreateMap<Pacote, PacoteDto>().ReverseMap();
            CreateMap<CriarPacoteDto, Pacote>().ReverseMap();
            CreateMap<AtualizarPacoteDto, Pacote>().ReverseMap();
            CreateMap<Reserva, ReservaDto>()
            .ForMember(d => d.StatuReserva, o => o.MapFrom(s => s.StatuReserva.ToString()));
            CreateMap<Reserva, MinhasReservasDto>()
           .ForMember(d => d.StatuReserva, o => o.MapFrom(s => s.StatuReserva.ToString()));
            CreateMap<CriarReservaDto, Reserva>().ReverseMap();
            CreateMap<AtualizarReservaDto, Reserva>().ReverseMap();
            CreateMap<Pagamento, PagamentoDto>()
            .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()));
            CreateMap<CrearPagamentoDto, Pagamento>().ReverseMap();
            CreateMap<AtualizarPagamentoDto, Pagamento>().ReverseMap();
        }
    }
}
