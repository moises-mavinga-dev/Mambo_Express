using Api_AgViagem.Models.Dto;
using Api_AgViagem.Models.Entidades;

namespace Api_AgViagem.Servicos.Repositorio.Interface
{
    public interface IReserva
    {
        Task<IEnumerable<Reserva>> LisrtarReservaAsync();
        Task<Reserva?> ListarResevaIdAsync(Guid id);
     
        Task<ReservaResponseDto> CriarReservaAsync(CriarReservaDto dto);
        Task<Reserva?> AtualizarReservaAsync(Guid id,Reserva reserva);
        Task<Reserva?> DeletarReservaAsync(Guid id);

        Task<IEnumerable<Reserva>> ListarReservasPorUsuarioAsync(string usuarioId);

       


    }
}
