using Api_AgViagem.Models.Entidades;

namespace Api_AgViagem.Servicos.Repositorio.Interface
{
    public interface IPagamento
    {
        Task<IEnumerable<Pagamento>> ListarPagamento();
        Task<Pagamento?> ListaPagamentoId(Guid id);
        Task<Pagamento> CriarPagamento(Pagamento pagamento);
        Task<Pagamento?> AtualizarPagamento(Guid id,Pagamento pagamento);
        Task<Pagamento?> DeletePagamento(Guid id);
       
    }
}
