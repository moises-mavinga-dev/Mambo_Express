using Mambo_Express.Data;
using Mambo_Express.Models.Entidades;

namespace Mambo_Express.Servicos.Repositorio.Interface
{
    public interface IDestino
    {

        Task<IEnumerable<Destino>> ListarDestinoAsync();
        Task<Destino> ListarDestinoIdAsync(Guid id);
        Task<Destino> CriarDestinoAsync(Destino destino);
        Task<Destino> AtualizaDestinoAsync(Guid id, Destino destino);
        Task<Destino> DeleteDestinoAsync(Guid id);
        

        
    }
}
