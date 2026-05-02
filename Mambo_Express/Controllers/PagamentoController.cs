using Mambo_Express.Models.Dto;
using Mambo_Express.Models.DTOs.Pagamento;
using Mambo_Express.Models.Entidades;
using Mambo_Express.Servicos.Repositorio.Interface;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Mambo_Express.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PagamentoController : ControllerBase
    {
        private readonly IPagamento _pagamento;
        private readonly IMapper _mapper;

        public PagamentoController(IPagamento pagamento, IMapper mapper)
        {
            _pagamento = pagamento;
            _mapper = mapper;
        }

      

        [HttpPost]
        public async Task<ActionResult<ResultadoPagamentoDto>> ProcessarPagamento([FromBody] CriarPagamentoDto dto)
        {
            var resultado = await _pagamento.ProcessarPagamentoAsync(dto);

            if (!resultado.Sucesso)
            {
                return BadRequest(resultado);
            }

            return CreatedAtAction(
                nameof(ObterPagamento),
                new { id = resultado.Pagamento?.Id },
                resultado);
        }

        [HttpGet]
        public async Task<ActionResult<List<PagamentoComReservaDto>>> ObterTodosPagamentos()
        {
            var pagamentos = await _pagamento.ObterTodosPagamentosAsync();
            return Ok(pagamentos);
        }

       

        [HttpGet("{id}")]
        public async Task<ActionResult<PagamentoComReservaDto>> ObterPagamento(Guid id)
        {
            var pagamento = await _pagamento.ObterPagamentoPorIdAsync(id);

            if (pagamento == null)
            {
                return NotFound(new { mensagem = "Pagamento não encontrado." });
            }

            return Ok(pagamento);
        }

        [HttpGet("reserva/{reservaId}")]
        public async Task<ActionResult<List<PagamentoDto>>> ObterPagamentosPorReserva(Guid reservaId)
        {
            var pagamentos = await _pagamento.ObterPagamentosPorReservaAsync(reservaId);
            return Ok(pagamentos);
        }

        [HttpGet("status/{id}")]
        public async Task<ActionResult<ConsultarStatusDto>> ConsultarStatus(Guid id)
        {
            var status = await _pagamento.ConsultarStatusPagamentoAsync(id);

            if (status == null)
            {
                return NotFound(new { mensagem = "Pagamento não encontrado." });
            }

            return Ok(status);
        }

        [HttpPut("{id}/status")]
        public async Task<ActionResult<ResultadoPagamentoDto>> AtualizarStatus(
            Guid id,
            [FromBody] AtualizarStatusDto dto)
        {
            var resultado = await _pagamento.AtualizarStatusAsync(id, dto);

            if (!resultado.Sucesso)
            {
                return BadRequest(resultado);
            }

            return Ok(resultado);
        }

        [HttpGet("status/{status}/listar")]
        public async Task<ActionResult<List<PagamentoDto>>> ObterPorStatus(string status)
        {
            var pagamentos = await _pagamento.ObterPagamentosPorStatusAsync(status);
            return Ok(pagamentos);
        }

        [HttpPost("{id}/cancelar")]
        public async Task<ActionResult<ResultadoPagamentoDto>> CancelarPagamento(Guid id)
        {
            var resultado = await _pagamento.CancelarPagamentoAsync(id);

            if (!resultado.Sucesso)
            {
                return BadRequest(resultado);
            }

            return Ok(resultado);
        }

        [HttpPost("{id}/estornar")]
        public async Task<ActionResult<ResultadoPagamentoDto>> CancelarPagamentoAprovado(Guid id)
        {
            var resultado = await _pagamento.EstornarPagamentoAsync(id);

            if (!resultado.Sucesso)
            {
                return BadRequest(resultado);
            }

            return Ok(resultado);
        }

        [HttpPost("{id}/confirmar")]
        public async Task<ActionResult<ResultadoPagamentoDto>> ConfirmarPagamento(Guid id)
        {
            var resultado = await _pagamento.ConfirmarPagamentoAsync(id);

            if (!resultado.Sucesso)
            {
                return BadRequest(resultado);
            }

            return Ok(resultado);
        }
    }
}
