using Mambo_Express.Models.Entidades;

namespace Mambo_Express.Servicos.Repositorio.Interface
{
    public interface IPacote
    {
        Task<IEnumerable<Pacote>> ListarPacoteAsync();
        Task<Pacote?> ListaPaccoteIdAsync(Guid id);
        Task<Pacote> CriaPacoteAsync(Pacote pacote);
        Task<Pacote> AtualizarPacoteAsync(Guid id, Pacote pacote);
        Task<Pacote?> DeletePacoteAsync(Guid id);
    }
}
