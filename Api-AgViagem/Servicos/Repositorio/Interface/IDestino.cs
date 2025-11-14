using Api_AgViagem.Data;
using Api_AgViagem.Models.Entidades;

namespace Api_AgViagem.Servicos.Repositorio.Interface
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
