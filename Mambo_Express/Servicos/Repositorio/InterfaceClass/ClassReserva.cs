using Mambo_Express.Data;
using Mambo_Express.Models.Dto;
using Mambo_Express.Models.Entidades;
using Mambo_Express.Models.Enums;
using Mambo_Express.Servicos.Repositorio.Interface;
using Microsoft.EntityFrameworkCore;

namespace Mambo_Express.Servicos.Repositorio.InterfaceClass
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
            return await _appDbContext.Reservas
            .Include(r => r.Pacote)
            .Include(r => r.Pagamento)
            .ToListAsync();
        }

        public async Task<Reserva?> ListarResevaIdAsync(Guid id)
        {
            return await _appDbContext.Reservas
            .Include(r => r.Pagamento)
            .Include(r => r.Pacote)
            .ThenInclude(p => p.Destino)
            .FirstOrDefaultAsync(r => r.Id == id);
        }

       public async Task<ReservaResponseDto> CriarReservaAsync(CriarReservaDto dto)
{
    var usuario = await _appDbContext.Users
        .FirstOrDefaultAsync(u => u.NomeUsuario.Trim().ToLower() == dto.NomeUsuario.Trim().ToLower());

    if (usuario == null)
    {
        throw new Exception($"Usuário '{dto.NomeUsuario}' não encontrado");
    }

    // Buscar o pacote já incluindo e validando o destino
    var pacote = await _appDbContext.Pacotes
        .Include(p => p.Destino)
        .FirstOrDefaultAsync(p => p.NomePacote == dto.NomePacote 
                                && p.Destino.NomeCidade == dto.NomeCidade);

    if (pacote == null)
    {
        throw new Exception($"Pacote '{dto.NomePacote}' não encontrado para o destino '{dto.NomeCidade}'");
    }

    if (dto.DataViagem < DateTime.Now)
        throw new Exception("Data da viagem não pode estar no passado");

    var reserva = new Reserva
    {
        UsuarioId = usuario.Id,
        DestinoId = pacote.DestinoId, // Pegar do pacote
        PacoteId = pacote.Id,
        DataReserva = DateTime.Now,
        DataViagem = dto.DataViagem,
        QuantidadePessoas = dto.QuantidadePessoas,
        ValorTotal = dto.QuantidadePessoas * pacote.Preco,
        StatuReserva = StatuReserva.Pendente
        
    };

    await _appDbContext.Reservas.AddAsync(reserva);
    await _appDbContext.SaveChangesAsync();

    return new ReservaResponseDto
    {
        Id = reserva.Id,
        NomeUsuario = usuario.NomeUsuario,
        NomePacote = pacote.NomePacote,
        NomeCidade = pacote.Destino.NomeCidade,
        QuantidadePessoas = reserva.QuantidadePessoas,
        ValorTotal = reserva.ValorTotal,
        DataReserva = reserva.DataReserva,
        DataViagem = reserva.DataViagem,
        Status = reserva.StatuReserva.ToString()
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
            var reservaExistente = await _appDbContext.Reservas.FirstOrDefaultAsync(r => r.Id == id);
            if (reservaExistente == null) return null;


            reservaExistente.PacoteId = reserva.PacoteId;
            reservaExistente.DataReserva = reserva.DataReserva;
            reservaExistente.DataViagem = reserva.DataViagem;
            reservaExistente.QuantidadePessoas = reserva.QuantidadePessoas;
            reservaExistente.ValorTotal = reserva.ValorTotal;
            reservaExistente.StatuReserva = reserva.StatuReserva; // Enum


            await _appDbContext.SaveChangesAsync();
            return reservaExistente;
        }

        public async Task<Reserva?> DeletarReservaAsync(Guid id)
        {
            var reservaExistente = await _appDbContext.Reservas.FirstOrDefaultAsync(r => r.Id == id);
            if (reservaExistente == null) return null;


            _appDbContext.Reservas.Remove(reservaExistente);
            await _appDbContext.SaveChangesAsync();

            return reservaExistente;
        }

        public async Task<IEnumerable<Reserva>> ListarReservasPorUsuarioAsync(string usuarioId)
        {
            return await _appDbContext.Reservas
            .Include(r => r.Pacote)
            .ThenInclude(p => p.Destino)
            .Include(r => r.Pagamento)
            .Where(r => r.UsuarioId == usuarioId)
            .OrderByDescending(r => r.DataReserva)
            .ToListAsync();
        }
    }




}

