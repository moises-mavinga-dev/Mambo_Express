using Api_AgViagem.Data;
using Api_AgViagem.Models.Entidades;
using Api_AgViagem.Servicos.Repositorio.Interface;
using Microsoft.EntityFrameworkCore;

namespace Api_AgViagem.Servicos.Repositorio.InterfaceClass
{
    public class ClassPagamento : IPagamento
    {
      private readonly AppDbContext _appDbContext;

        public ClassPagamento(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task<IEnumerable<Pagamento>> ListarPagamento()
        {
            return await _appDbContext.Pagamentos.ToListAsync();
        }
        public async Task<Pagamento?> ListaPagamentoId(Guid id)
        {
            var listId= await _appDbContext.Pagamentos.FirstOrDefaultAsync(x => x.Id==id);
            if (listId == null)
            {
                return null;
            }
            return listId;
        }

        public async Task<Pagamento> CriarPagamento(Pagamento pagamento)
        {
            await _appDbContext.Pagamentos.AddAsync(pagamento);
            await _appDbContext.SaveChangesAsync();
            return pagamento;
        }
        public async Task<Pagamento?> AtualizarPagamento(Guid id, Pagamento pagamento)
        {
            var listId = await _appDbContext.Pagamentos.FirstOrDefaultAsync(x => x.Id == id);
            if (listId == null)
            {
                return null;
            }

            listId.ReservaId = pagamento.ReservaId;
            listId.Valor= pagamento.Valor;
            listId.MetodoPagamento= pagamento.MetodoPagamento;
            listId.DataPagamento=pagamento.DataPagamento;
            listId.Status= pagamento.Status;
            await _appDbContext.SaveChangesAsync();
            return listId;
        }
        public async Task<Pagamento?> DeletePagamento(Guid id)
        {
            var listId = await _appDbContext.Pagamentos.FirstOrDefaultAsync(x => x.Id == id);
            if (listId == null)
            {
                return null;
            }

            _appDbContext.Pagamentos.Remove(listId);
            await _appDbContext.SaveChangesAsync();

            return listId;

        }

      
    }
}
