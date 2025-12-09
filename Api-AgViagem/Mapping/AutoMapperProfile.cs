using Api_AgViagem.Models.Dto;
using Api_AgViagem.Models.DTOs.Pagamento;
using Api_AgViagem.Models.Entidades;
using Api_AgViagem.Models.Enums;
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
            //  CreateMap<CriarReservaDto, Reserva>().ReverseMap();
              CreateMap<AtualizarReservaDto, Reserva>().ReverseMap();
            // Reserva -> ReservaResponseDto
            CreateMap<Reserva, ReservaResponseDto>()
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.StatuReserva.ToString()));
            // DTOs de criação -> Entidades
            CreateMap<CriarReservaDto, Reserva>()
            .ForMember(dest => dest.StatuReserva, opt => opt.MapFrom(src => StatuReserva.Pendente))
            .ForMember(dest => dest.DataReserva, opt => opt.MapFrom(src => DateTime.Now));


            // Pagamento -> PagamentoDto
            CreateMap<Pagamento, PagamentoDto>()
                .ForMember(dest => dest.Status,
                    opt => opt.MapFrom(src => src.Status.ToString()))
                .ForMember(dest => dest.StatusCodigo,
                    opt => opt.MapFrom(src => (int)src.Status))
                .ForMember(dest => dest.StatusDescricao,
                    opt => opt.MapFrom(src => ObterDescricaoStatus(src.Status)));

            // Pagamento -> PagamentoComReservaDto
            CreateMap<Pagamento, PagamentoComReservaDto>()
                .ForMember(dest => dest.Status,
                    opt => opt.MapFrom(src => src.Status.ToString()))
                .ForMember(dest => dest.StatusCodigo,
                    opt => opt.MapFrom(src => (int)src.Status))
                .ForMember(dest => dest.StatusDescricao,
                    opt => opt.MapFrom(src => ObterDescricaoStatus(src.Status)))
                .ForMember(dest => dest.Reserva,
                    opt => opt.MapFrom(src => src.Reserva));

            // Reserva -> ReservaResumidaDto
            CreateMap<Reserva, ReservaResumidaDto>()
                .ForMember(dest => dest.NomeUsuario,
                    opt => opt.MapFrom(src => src.UsuarioId != null ? src.UsuarioId : null));

            // CriarPagamentoDto -> Pagamento
            CreateMap<CriarPagamentoDto, Pagamento>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Reserva, opt => opt.Ignore())
                .ForMember(dest => dest.DataPagamento, opt => opt.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => StatuPagamento.Pendente))
                .ForMember(dest => dest.CodigoTransacao,
                    opt => opt.MapFrom(src => Guid.NewGuid().ToString("N").ToUpper()));
        }

        private static string ObterDescricaoStatus(StatuPagamento status)
        {
            return status switch
            {
                StatuPagamento.Pendente => "Aguardando processamento",
                StatuPagamento.Processando => "Processamento em andamento",
                StatuPagamento.Aprovado => "Pagamento aprovado com sucesso",
                StatuPagamento.Recusado => "Pagamento recusado pela operadora",
                StatuPagamento.Cancelado => "Pagamento cancelado pelo usuário",
                StatuPagamento.Estornado => "Pagamento estornado",
                StatuPagamento.Expirado => "Pagamento expirado",
                StatuPagamento.AguardandoConfirmacao => "Aguardando confirmação manual",
                _ => "Status desconhecido"
            };
        }
    }
}
