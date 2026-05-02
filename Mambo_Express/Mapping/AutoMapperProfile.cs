using Mambo_Express.Models.Dto;
using Mambo_Express.Models.DTOs.Pagamento;
using Mambo_Express.Models.Entidades;
using Mambo_Express.Models.Enums;
using AutoMapper;

public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        // ===== DESTINO =====
        CreateMap<Destino, DestinoDto>();

        CreateMap<CriarDestinoDto, Destino>();
        CreateMap<AtualizarDestinoDto, Destino>();

        // ===== PACOTE =====
        CreateMap<Pacote, PacoteDto>()
      .ForMember(dest => dest.NomeCidade,
          opt => opt.MapFrom(src => src.Destino.NomeCidade));

        CreateMap<Pacote, PacoteReservaDto>()
            .ForMember(dest => dest.NomeCidade,
                opt => opt.MapFrom(src => src.Destino.NomeCidade));


        CreateMap<CriarPacoteDto, Pacote>();
        CreateMap<AtualizarPacoteDto, Pacote>();
        // ===== RESERVA =====
        CreateMap<Reserva, ReservaDto>()
            .ForMember(d => d.StatuReserva,
                o => o.MapFrom(s => s.StatuReserva.ToString()));

        CreateMap<Reserva, MinhasReservasDto>()
            .ForMember(d => d.StatuReserva,
                o => o.MapFrom(s => s.StatuReserva.ToString()))
            .ForMember(d => d.NomePacote,
                o => o.MapFrom(s => s.Pacote.NomePacote))
            .ForMember(d => d.NomeCidade,
                o => o.MapFrom(s => s.Pacote.Destino.NomeCidade))
            .ForMember(d => d.PagamentoConfirmado,
                o => o.MapFrom(s => s.Pagamento != null &&
                                    s.Pagamento.Status == StatuPagamento.Aprovado));

        CreateMap<Reserva, ReservaResponseDto>()
            .ForMember(dest => dest.Status,
                opt => opt.MapFrom(src => src.StatuReserva.ToString()));

        CreateMap<CriarReservaDto, Reserva>()
            .ForMember(dest => dest.StatuReserva,
                opt => opt.MapFrom(_ => StatuReserva.Pendente))
            .ForMember(dest => dest.DataReserva,
                opt => opt.MapFrom(_ => DateTime.Now));

        CreateMap<AtualizarReservaDto, Reserva>();

        // ===== PAGAMENTO =====
        CreateMap<Pagamento, PagamentoDto>()
            .ForMember(dest => dest.Status,
                opt => opt.MapFrom(src => src.Status.ToString()))
            .ForMember(dest => dest.StatusCodigo,
                opt => opt.MapFrom(src => (int)src.Status))
            .ForMember(dest => dest.StatusDescricao,
                opt => opt.MapFrom(src => ObterDescricaoStatus(src.Status)));

        CreateMap<CriarPagamentoDto, Pagamento>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Reserva, opt => opt.Ignore())
            .ForMember(dest => dest.DataPagamento,
                opt => opt.MapFrom(_ => DateTime.Now))
            .ForMember(dest => dest.Status,
                opt => opt.MapFrom(_ => StatuPagamento.Pendente))
            .ForMember(dest => dest.CodigoTransacao,
                opt => opt.MapFrom(_ => Guid.NewGuid().ToString("N").ToUpper()));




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
