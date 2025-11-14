using Api_AgViagem.Data;
using Api_AgViagem.Models.Dto;
using Api_AgViagem.Models.Entidades;
using Api_AgViagem.Models.Enums;
using Api_AgViagem.Servicos.Repositorio.Interface;
using Microsoft.EntityFrameworkCore;

namespace Api_AgViagem.Servicos.Repositorio.InterfaceClass
{
    public class ClassReserva : IReserva
    {
        private readonly AppDbContext _appDbContext;

        public ClassReserva(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        
        public async Task<IEnumerable<Reserva>> LisrtarReservaAsync()
        {
            return await _appDbContext.Reservas.ToListAsync();
        }

        public async Task<Reserva?> ListarResevaIdAsync(Guid id)
        {
            var ReservId= await _appDbContext.Reservas.FirstOrDefaultAsync(x => x.Id.Equals(id));

            if (ReservId == null)
            {
                return null;
            }

            return ReservId;
        }

        public async Task<ReservaResponseDto> CriarReservaAsync(CriarReservaDto dto)
        {
            var usuario = await _appDbContext.Users
                .FirstOrDefaultAsync(u => u.NomeUsuario == dto.NomeUsuario);

            if (usuario == null)
                throw new Exception($"Usuário '{dto.NomeUsuario}' não encontrado");

            var pacote = await _appDbContext.Pacotes
                .FirstOrDefaultAsync(p => p.NomePacote == dto.NomePacote);

            if (pacote == null)
                throw new Exception($"Pacote '{dto.NomePacote}' não encontrado");

            // Validar datas
            if (dto.DataViagem < dto.DataReserva)
                throw new Exception("Data da viagem não pode ser anterior à data da reserva");

            if (dto.DataViagem < DateTime.Now)
                throw new Exception("Data da viagem não pode estar no passado");


            var reserva = new Reserva
            {
               
                UsuarioId = usuario.Id,
                PacoteId = pacote.Id,
                DataReserva = DateTime.Now,
                DataViagem=DateTime.Now
            };

            _appDbContext.Reservas.Add(reserva);
            await _appDbContext.SaveChangesAsync();
            
           return new ReservaResponseDto
           {
               NomeUsuario = usuario.NomeUsuario,
                NomePacote = pacote.NomePacote,
                QuantidadePessoas=reserva.QuantidadePessoas,
                DataReserva = reserva.DataReserva,
                DataViagem=reserva.DataViagem
            };
        }



        /*  public async Task<Reserva> CriarReservaAsync(Reserva reserva)
          {

                   await _appDbContext.Reservas.AddAsync(reserva);
                       await _appDbContext.SaveChangesAsync();
                       return reserva;

         }*/
        public async Task<Reserva?> AtualizarReservaAsync(Guid id, Reserva reserva)
        {
            var ReservId = await _appDbContext.Reservas.FirstOrDefaultAsync(x => x.Id.Equals(id));
            if(ReservId == null)
            {
                return null;
            }

           
            // ReservId.UsuarioId = reserva.UsuarioId;
            ReservId.StatuReserva= reserva.StatuReserva;
            ReservId.PacoteId = reserva.PacoteId;
           // ReservId.Pagamento= reserva.Pagamento;
            ReservId.StatuReserva = reserva.StatuReserva;
            ReservId.DataReserva = reserva.DataReserva;
            await _appDbContext.SaveChangesAsync();
            return ReservId;
        }

        public async Task<Reserva?> DeletarReservaAsync(Guid id)
        {
            var ReservId = await _appDbContext.Reservas.FirstOrDefaultAsync(x => x.Id.Equals(id));
            if (ReservId == null)
            {
                return null;
            }

            _appDbContext.Reservas.Remove(ReservId);
            await _appDbContext.SaveChangesAsync();
            return ReservId;
        }

        public async Task<IEnumerable<Reserva>> ListarReservasPorUsuarioAsync(string usuarioId)
        {
            return await _appDbContext.Reservas
                .Include(r => r.Pacote) // Inclui os dados do pacote
                    .ThenInclude(p => p.Destino) // Se precisar do destino também
                .Include(r => r.Pagamento) // Inclui pagamento se existir
                .Where(r => r.UsuarioId == usuarioId)
                .OrderByDescending(r => r.DataReserva) // Mais recentes primeiro
                .ToListAsync();
        }






    }
}
