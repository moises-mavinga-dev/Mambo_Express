using Api_AgViagem.Data;
using Api_AgViagem.Models.Entidades;
using Api_AgViagem.Servicos.Repositorio.Interface;
using Microsoft.EntityFrameworkCore;

namespace Api_AgViagem.Servicos.Repositorio.InterfaceClass
{
    public class ClassPacote : IPacote
    {
        private readonly AppDbContext _appDbContext;

        public ClassPacote(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task<IEnumerable<Pacote>> ListarPacoteAsync()
        {
            return await _appDbContext.Pacotes.ToListAsync();
        }

        public async Task<Pacote?> ListaPaccoteIdAsync(Guid id)
        {
           
            var paoteId = await _appDbContext.Pacotes.FirstOrDefaultAsync(x => x.Id.Equals(id));
            if (paoteId == null)
            {
                return null;
            }

            return paoteId;
        }

       

        public async Task<Pacote> CriaPacoteAsync(Pacote pacote)
        {
            await _appDbContext.Pacotes.AddAsync(pacote);
            await _appDbContext.SaveChangesAsync();
            return pacote;
        }

        public async Task<Pacote> AtualizarPacoteAsync(Guid id,Pacote pacote)
        {
            var pacoteId= await _appDbContext.Pacotes.FirstOrDefaultAsync( x => x.Id.Equals(id));
            if(pacoteId == null)
            {
                return null;
            }

            pacoteId.NomePacote=pacote.NomePacote;
            pacoteId.PrecoPorPessoa=pacote.PrecoPorPessoa;
            pacoteId.Duracao=pacote.Duracao;
            pacoteId.VagasDisponiveis = pacote.VagasDisponiveis;
            pacoteId.DestinoId = pacote.DestinoId;
            pacoteId.Reservas=pacote.Reservas;
            await _appDbContext.SaveChangesAsync();
            return pacoteId;

        }
        public async Task<Pacote?> DeletePacoteAsync(Guid id)
        {
            var pacoteId = await _appDbContext.Pacotes.FirstOrDefaultAsync(x => x.Id.Equals(id));
            if (pacoteId == null)
            {
                return null;
            }

            _appDbContext.Remove(pacoteId);
            await _appDbContext.SaveChangesAsync();
            return pacoteId;
        }


    }
}
