using Mambo_Express.Models.Dto;
using Mambo_Express.Models.DTOs.Pagamento;
using Mambo_Express.Models.Entidades;

namespace Mambo_Express.Servicos.Repositorio.Interface
{
    public interface IPagamento
    {
        Task<List<PagamentoComReservaDto>> ObterTodosPagamentosAsync();
       
        Task<ResultadoPagamentoDto> ProcessarPagamentoAsync(CriarPagamentoDto dto);
        Task<PagamentoComReservaDto?> ObterPagamentoPorIdAsync(Guid pagamentoId);
        Task<List<PagamentoDto>> ObterPagamentosPorReservaAsync(Guid reservaId);
        Task<ConsultarStatusDto?> ConsultarStatusPagamentoAsync(Guid pagamentoId);
        Task<ResultadoPagamentoDto> AtualizarStatusAsync(Guid pagamentoId, AtualizarStatusDto dto);
        Task<ResultadoPagamentoDto> EstornarPagamentoAsync(Guid pagamentoId);
        Task<ResultadoPagamentoDto> ConfirmarPagamentoAsync(Guid pagamentoId);
        Task<ResultadoPagamentoDto> CancelarPagamentoAsync(Guid pagamentoId);
        Task<List<PagamentoDto>> ObterPagamentosPorStatusAsync(string status);

    }
}
