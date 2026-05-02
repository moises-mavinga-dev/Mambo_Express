using Api_AgViagem.Models.Entidades;

namespace Api_AgViagem.Servicos.Repositorio.Interface
{
    public interface IUsuario
    {
        Task<IEnumerable<Usuario>> BuscarUsuarioAsync();
        Task<Usuario>BuscarUsuarioIdAsync(Guid id);
        Task<Usuario> CriarUsuarioAsync(Usuario usuario);
        Task<Usuario?> AtualizaUsuarioAsync(Guid id,Usuario usuario);
        Task<Usuario?> DeletaUsuarioAsync(Guid id);

    }
}
