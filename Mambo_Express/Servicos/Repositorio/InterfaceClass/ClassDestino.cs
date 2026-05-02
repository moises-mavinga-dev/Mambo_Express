using Mambo_Express.Data;
using Mambo_Express.Models.Entidades;
using Mambo_Express.Servicos.Repositorio.Interface;
using Microsoft.EntityFrameworkCore;

namespace Mambo_Express.Servicos.Repositorio.InterfaceClass
{
    public class ClassDestino : IDestino
    {
        private readonly AppDbContext  _appDbContext;

        public ClassDestino(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task<IEnumerable<Destino>> ListarDestinoAsync()
        {
            return await _appDbContext.Destinos.ToListAsync();
        }

        public async Task<Destino> ListarDestinoIdAsync(Guid id)
        {
            var existDestino=await _appDbContext.Destinos.FirstOrDefaultAsync(x => x.Id == id);
            if (existDestino == null)
            return null;
            return existDestino;
        }

        public async Task<Destino> CriarDestinoAsync(Destino destino)
        {
            await _appDbContext.Destinos.AddAsync(destino);
            await _appDbContext.SaveChangesAsync();
            return destino;
        }

        public async Task<Destino> AtualizaDestinoAsync(Guid id,Destino destino)
        {
            var existDestino = await _appDbContext.Destinos.FirstOrDefaultAsync(x=>x.Id.Equals(id));
            if (existDestino == null)
            {
                return null;
            }


            existDestino.NomeCidade = destino.NomeCidade;
            existDestino.Pais = destino.Pais;
            existDestino.Descricao = destino.Descricao;
            existDestino.Imagem = destino.Imagem;
            existDestino.Pacotes = destino.Pacotes;
            await _appDbContext.SaveChangesAsync();
            return existDestino;
        }

      
        public async Task<Destino> DeleteDestinoAsync(Guid id)
        {
            var existeDestino =await _appDbContext.Destinos.FirstOrDefaultAsync(x=>x.Id.Equals(id));
            if (existeDestino == null)
            {
                return null;
            }
            _appDbContext.Destinos.Remove(existeDestino);
            await _appDbContext.SaveChangesAsync();
            return existeDestino;
        }

        

       
    }
}
