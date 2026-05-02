using Mambo_Express.Models.Dto;
using Mambo_Express.Models.Entidades;
using Mambo_Express.Models.Enums;
using Mambo_Express.Servicos.Repositorio.Interface;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Mambo_Express.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    
    public class ReservaController : ControllerBase
    {
        private readonly IReserva _reserva;
        private readonly IMapper _mapper;
        public ReservaController(IReserva reserva, IMapper mapper)
        {
            _reserva = reserva;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ReservaDto>>> todasReservas()
        {
            var listarDomin = await _reserva.LisrtarReservaAsync();
            var Reservadto= _mapper.Map<List<ReservaDto>>(listarDomin);
            
            return Ok(Reservadto);
        }

        [HttpGet]
        [Route("{id:guid}")]
        public async Task<ActionResult<ReservaDto>> DetalhesReserva([FromRoute] Guid id)
        {
            var listaDomin = await _reserva.ListarResevaIdAsync(id);
            if (listaDomin == null)
            {
                return BadRequest("Reserva não encontrada");
            }
            var ReservaDto = _mapper.Map<ReservaDto>(listaDomin);

            return Ok(ReservaDto);
        }



        [HttpGet("minhas-reservas")]
        [Authorize] // Garante que o usuário está autenticado
        public async Task<ActionResult<IEnumerable<MinhasReservasDto>>> MinhasReservas()
        {
            try
            {
                // Pega o ID do usuário autenticado do token JWT
                var usuarioId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrEmpty(usuarioId))
                    return Unauthorized("Usuário não autenticado");

                var reservas = await _reserva.ListarReservasPorUsuarioAsync(usuarioId);

                // Mapeia para o DTO
                var resultado = reservas.Select(r => new MinhasReservasDto
                {
                    Id = r.Id,
                    NomePacote = r.Pacote?.NomePacote ?? "N/A",
                    NomeCidade = r.Pacote?.Destino?.NomeCidade ?? "N/A",
                    DataReserva = r.DataReserva,
                    DataViagem = r.DataViagem,
                    QuantidadePessoas = r.QuantidadePessoas,
                    ValorTotal = r.ValorTotal,
                    StatuReserva = r.StatuReserva,
                    PagamentoConfirmado = r.Pagamento?.Status == StatuPagamento.Aprovado,
                    //  StatuPagamento= r.Pagamento.Status
                });

                return Ok(resultado);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro ao buscar reservas: {ex.Message}");
            }
        }


       [HttpPost]
        public async Task<ActionResult<ReservaDto>> criarReserva ([FromBody] CriarReservaDto dto )
        {
            /* var ReservaDomin = _mapper.Map<Reserva>(Dto);
             ReservaDomin = await _reserva.CriarReservaAsync(ReservaDomin);

             var ReservaDto = _mapper.Map<ReservaDto>(ReservaDomin);
             return CreatedAtAction(nameof(ListarId), new { id = ReservaDto.Id },ReservaDto);*/
 
            var reservaDomin = await _reserva.CriarReservaAsync(dto);

            var reservaresponseDto = _mapper.Map<ReservaResponseDto>(reservaDomin);

            return CreatedAtAction(nameof(DetalhesReserva), new { id = reservaresponseDto.Id }, reservaresponseDto);

        }

        [HttpPut]
        [Route("{id:guid}")]
        public async Task<ActionResult<ReservaDto>> Atualizar([FromRoute] Guid id, [FromBody] AtualizarReservaDto reservaDto)
        {
            var ReservaDomin = _mapper.Map<Reserva>(reservaDto);
            ReservaDomin = await _reserva.AtualizarReservaAsync(id, ReservaDomin);

            var ReservaDto = _mapper.Map<ReservaDto>(ReservaDomin);
            return Ok(ReservaDto);
        }

        [HttpDelete]
        [Route("{id:guid}")]

        public async Task<ActionResult<ReservaDto>> cancelarReserva([FromRoute] Guid id)
        {
            var ReservaDomin= await _reserva.DeletarReservaAsync(id);
            if(ReservaDomin == null)
            {
                return BadRequest();
            }
            var ReservaDto = _mapper.Map<ReservaDto>(ReservaDomin);

            return Ok(ReservaDto);
        }




        [HttpGet("minhas/{id}")]
        [Authorize]
        public async Task<ActionResult<MinhasReservasDto>> MinhaReservaDetalhes(Guid id)
        {
            try
            {
                var usuarioId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrEmpty(usuarioId))
                    return Unauthorized(new { message = "Usuário não autenticado" });

                // ✅ Chamando o método correto
                var reserva = await _reserva.ListarResevaIdAsync(id);

                if (reserva == null)
                    return NotFound(new { message = "Reserva não encontrada" });

                if (reserva.UsuarioId != usuarioId)
                    return Forbid();

                var resultado = _mapper.Map<MinhasReservasDto>(reserva);

                return Ok(resultado);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Erro ao buscar detalhes da reserva",
                    error = ex.Message,
                    stackTrace = ex.StackTrace
                });
            }
        }
    }
}
