using Mambo_Express.Data;
using Mambo_Express.Models.Dto;
using Mambo_Express.Models.DTOs.Pagamento;
using Mambo_Express.Models.Entidades;
using Mambo_Express.Models.Enums;
using Mambo_Express.Servicos.Repositorio.Interface;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace Mambo_Express.Servicos.Repositorio.InterfaceClass
{
    public class ClassPagamento : IPagamento
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public ClassPagamento(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ResultadoPagamentoDto> ProcessarPagamentoAsync(CriarPagamentoDto dto)
        {
            try
            {
                // Validar se a reserva existe
                var reserva = await _context.Reservas
                    .Include(r => r.Pagamento)
                    .FirstOrDefaultAsync(r => r.Id == dto.ReservaId);

                if (reserva == null)
                {
                    return new ResultadoPagamentoDto
                    {
                        Sucesso = false,
                        Mensagem = "Reserva não encontrada."
                    };
                }

                // Validar valor
                if (dto.Valor <= 0)
                {
                    return new ResultadoPagamentoDto
                    {
                        Sucesso = false,
                        Mensagem = "Valor do pagamento deve ser maior que zero."
                    };
                }

                // Validar método de pagamento
                var metodosValidos = new[] { "Cartao", "PIX", "Boleto", "TransferenciaBancaria" };
                if (!metodosValidos.Contains(dto.MetodoPagamento))
                {
                    return new ResultadoPagamentoDto
                    {
                        Sucesso = false,
                        Mensagem = "Método de pagamento inválido. Métodos aceitos: Cartao, PIX, Boleto, TransferenciaBancaria"
                    };
                }

                // Mapear DTO para entidade
                var pagamento = _mapper.Map<Pagamento>(dto);

                // Simular processamento de pagamento
                pagamento.Status = StatuPagamento.Processando;
                await Task.Delay(500); // Simula processamento

                var sucesso = await SimularProcessamentoPagamentoAsync(pagamento);

                if (sucesso)
                {
                    pagamento.Status = dto.MetodoPagamento == "Boleto"
                        ? StatuPagamento.AguardandoConfirmacao
                        : StatuPagamento.Aprovado;
                }
                else
                {
                    pagamento.Status = StatuPagamento.Recusado;
                }

                // Salvar no banco de dados
                _context.Pagamentos.Add(pagamento);
                await _context.SaveChangesAsync();

                // Mapear para DTO de retorno
                var pagamentoDto = _mapper.Map<PagamentoDto>(pagamento);

                return new ResultadoPagamentoDto
                {
                    Sucesso = pagamento.Status == StatuPagamento.Aprovado,
                    Mensagem = pagamento.Status == StatuPagamento.Aprovado
                        ? "Pagamento processado com sucesso!"
                        : "Pagamento recusado. Tente novamente.",
                    Pagamento = pagamentoDto
                };
            }
            catch (Exception ex)
            {
                return new ResultadoPagamentoDto
                {
                    Sucesso = false,
                    Mensagem = $"Erro ao processar pagamento: {ex.Message}"
                };
            }
        }

        public async Task<PagamentoComReservaDto?> ObterPagamentoPorIdAsync(Guid pagamentoId)
        {
            var pagamento = await _context.Pagamentos
                .Include(p => p.Reserva)
                    .ThenInclude(r => r.Usuario)
                .Include(p => p.Reserva)
                    .ThenInclude(r => r.Pacote)
                .FirstOrDefaultAsync(p => p.Id == pagamentoId);

            return pagamento != null ? _mapper.Map<PagamentoComReservaDto>(pagamento) : null;
        }
        public async Task<List<PagamentoDto>> ObterPagamentosPorReservaAsync(Guid reservaId)
        {
            var pagamentos = await _context.Pagamentos
                .Where(p => p.ReservaId == reservaId)
                .OrderByDescending(p => p.DataPagamento)
                .ToListAsync();

            return _mapper.Map<List<PagamentoDto>>(pagamentos);
        }

        public async Task<ConsultarStatusDto?> ConsultarStatusPagamentoAsync(Guid pagamentoId)
        {
            var pagamento = await _context.Pagamentos
                .FirstOrDefaultAsync(p => p.Id == pagamentoId);

            if (pagamento == null)
            {
                return null;
            }

            return new ConsultarStatusDto
            {
                PagamentoId = pagamento.Id,
                Status = pagamento.Status.ToString(),
                StatusCodigo = (int)pagamento.Status,
                StatusDescricao = ObterDescricaoStatus(pagamento.Status),
                CodigoTransacao = pagamento.CodigoTransacao,
                DataConsulta = DateTime.Now,
                PodeEstornar = pagamento.Status == StatuPagamento.Aprovado,
                PodeConfirmar = pagamento.Status == StatuPagamento.Pendente ||
                               pagamento.Status == StatuPagamento.AguardandoConfirmacao,
                PodeCancelar = pagamento.Status == StatuPagamento.Pendente ||
                              pagamento.Status == StatuPagamento.AguardandoConfirmacao
            };
        }

        public async Task<ResultadoPagamentoDto> AtualizarStatusAsync(Guid pagamentoId, AtualizarStatusDto dto)
        {
            try
            {
                var pagamento = await _context.Pagamentos
                    .FirstOrDefaultAsync(p => p.Id == pagamentoId);

                if (pagamento == null)
                {
                    return new ResultadoPagamentoDto
                    {
                        Sucesso = false,
                        Mensagem = "Pagamento não encontrado."
                    };
                }

                // Validar transição de status
                if (!Enum.TryParse<StatuPagamento>(dto.NovoStatus, true, out var novoStatus))
                {
                    return new ResultadoPagamentoDto
                    {
                        Sucesso = false,
                        Mensagem = "Status inválido."
                    };
                }

                if (!ValidarTransicaoStatus(pagamento.Status, novoStatus))
                {
                    return new ResultadoPagamentoDto
                    {
                        Sucesso = false,
                        Mensagem = $"Transição de status inválida: {pagamento.Status} -> {novoStatus}"
                    };
                }

                pagamento.Status = novoStatus;
                await _context.SaveChangesAsync();

                var pagamentoDto = _mapper.Map<PagamentoDto>(pagamento);

                return new ResultadoPagamentoDto
                {
                    Sucesso = true,
                    Mensagem = $"Status atualizado para: {ObterDescricaoStatus(novoStatus)}",
                    Pagamento = pagamentoDto
                };
            }
            catch (Exception ex)
            {
                return new ResultadoPagamentoDto
                {
                    Sucesso = false,
                    Mensagem = $"Erro ao atualizar status: {ex.Message}"
                };
            }
        }

        public async Task<List<PagamentoDto>> ObterPagamentosPorStatusAsync(string status)
        {
            if (!Enum.TryParse<StatuPagamento>(status, true, out var statusEnum))
            {
                return new List<PagamentoDto>();
            }

            var pagamentos = await _context.Pagamentos
                .Where(p => p.Status == statusEnum)
                .OrderByDescending(p => p.DataPagamento)
                .ToListAsync();

            return _mapper.Map<List<PagamentoDto>>(pagamentos);
        }

        public async Task<ResultadoPagamentoDto> CancelarPagamentoAsync(Guid pagamentoId)
        {
            try
            {
                var pagamento = await _context.Pagamentos
                    .FirstOrDefaultAsync(p => p.Id == pagamentoId);

                if (pagamento == null)
                {
                    return new ResultadoPagamentoDto
                    {
                        Sucesso = false,
                        Mensagem = "Pagamento não encontrado."
                    };
                }

                if (pagamento.Status != StatuPagamento.Pendente &&
                    pagamento.Status != StatuPagamento.AguardandoConfirmacao)
                {
                    return new ResultadoPagamentoDto
                    {
                        Sucesso = false,
                        Mensagem = "Apenas pagamentos pendentes podem ser cancelados."
                    };
                }

                pagamento.Status = StatuPagamento.Cancelado;
                await _context.SaveChangesAsync();

                var pagamentoDto = _mapper.Map<PagamentoDto>(pagamento);

                return new ResultadoPagamentoDto
                {
                    Sucesso = true,
                    Mensagem = "Pagamento cancelado com sucesso!",
                    Pagamento = pagamentoDto
                };
            }
            catch (Exception ex)
            {
                return new ResultadoPagamentoDto
                {
                    Sucesso = false,
                    Mensagem = $"Erro ao cancelar pagamento: {ex.Message}"
                };
            }
        }

        public async Task<ResultadoPagamentoDto> EstornarPagamentoAsync(Guid pagamentoId)
        {
            try
            {
                var pagamento = await _context.Pagamentos
                    .FirstOrDefaultAsync(p => p.Id == pagamentoId);

                if (pagamento == null)
                {
                    return new ResultadoPagamentoDto
                    {
                        Sucesso = false,
                        Mensagem = "Pagamento não encontrado."
                    };
                }

                if (pagamento.Status != StatuPagamento.Aprovado)
                {
                    return new ResultadoPagamentoDto
                    {
                        Sucesso = false,
                        Mensagem = "Apenas pagamentos aprovados podem ser estornados."
                    };
                }

                // Simular estorno
                var sucessoEstorno = await SimularEstornoAsync(pagamento);

                if (sucessoEstorno)
                {
                    pagamento.Status = StatuPagamento.Estornado;
                    await _context.SaveChangesAsync();

                    var pagamentoDto = _mapper.Map<PagamentoDto>(pagamento);

                    return new ResultadoPagamentoDto
                    {
                        Sucesso = true,
                        Mensagem = "Pagamento estornado com sucesso!",
                        Pagamento = pagamentoDto
                    };
                }

                return new ResultadoPagamentoDto
                {
                    Sucesso = false,
                    Mensagem = "Falha ao processar estorno. Tente novamente."
                };
            }
            catch (Exception ex)
            {
                return new ResultadoPagamentoDto
                {
                    Sucesso = false,
                    Mensagem = $"Erro ao estornar pagamento: {ex.Message}"
                };
            }
        }

        public async Task<ResultadoPagamentoDto> ConfirmarPagamentoAsync(Guid pagamentoId)
        {
            try
            {
                var pagamento = await _context.Pagamentos
                    .FirstOrDefaultAsync(p => p.Id == pagamentoId);

                if (pagamento == null)
                {
                    return new ResultadoPagamentoDto
                    {
                        Sucesso = false,
                        Mensagem = "Pagamento não encontrado."
                    };
                }

                if (pagamento.Status != StatuPagamento.Pendente)
                {
                    return new ResultadoPagamentoDto
                    {
                        Sucesso = false,
                        Mensagem = "Apenas pagamentos pendentes ou aguardando confirmação podem ser confirmados."
                    };
                }

                pagamento.Status = StatuPagamento.Aprovado;
                await _context.SaveChangesAsync();
                //_logger.LogInformation($"Pagamento {pagamentoId} confirmado manualmente");

                var pagamentoDto = _mapper.Map<PagamentoDto>(pagamento);

                return new ResultadoPagamentoDto
                {
                    Sucesso = true,
                    Mensagem = "Pagamento confirmado com sucesso!",
                    Pagamento = pagamentoDto
                };
            }
            catch (Exception ex)
            {
                return new ResultadoPagamentoDto
                {
                    Sucesso = false,
                    Mensagem = $"Erro ao confirmar pagamento: {ex.Message}"
                };
            }
        }

        // Métodos privados auxiliares
        private static string ObterDescricaoStatus(StatuPagamento status)
        {
            return status switch
            {
                StatuPagamento.Pendente => "Aguardando processamento",
                StatuPagamento.Processando => "Processamento em andamento",
                StatuPagamento.Aprovado => "Pagamento aprovado com sucesso",
                StatuPagamento.Recusado => "Pagamento recusado pela operadora",
                StatuPagamento.Cancelado => "Pagamento cancelado pelo usuário",
                StatuPagamento.Estornado => "Pagamento estornado",
                StatuPagamento.Expirado => "Pagamento expirado",
                StatuPagamento.AguardandoConfirmacao => "Aguardando confirmação manual",
                _ => "Status desconhecido"
            };
        }

        private static bool ValidarTransicaoStatus(StatuPagamento statusAtual, StatuPagamento novoStatus)
        {
            // Define transições válidas de status
            var transicoesValidas = new Dictionary<StatuPagamento, List<StatuPagamento>>
            {
                { StatuPagamento.Pendente, new List<StatuPagamento>
                    { StatuPagamento.Processando, StatuPagamento.Cancelado, StatuPagamento.Expirado } },

                { StatuPagamento.Processando, new List<StatuPagamento>
                    { StatuPagamento.Aprovado, StatuPagamento.Recusado, StatuPagamento.AguardandoConfirmacao } },

                { StatuPagamento.AguardandoConfirmacao, new List<StatuPagamento>
                    { StatuPagamento.Aprovado, StatuPagamento.Cancelado, StatuPagamento.Expirado } },

                { StatuPagamento.Aprovado, new List<StatuPagamento>
                    { StatuPagamento.Estornado } },

                { StatuPagamento.Recusado, new List<StatuPagamento>() },
                { StatuPagamento.Cancelado, new List<StatuPagamento>() },
                { StatuPagamento.Estornado, new List<StatuPagamento>() },
                { StatuPagamento.Expirado, new List<StatuPagamento>() }
            };

            return transicoesValidas.ContainsKey(statusAtual) &&
                   transicoesValidas[statusAtual].Contains(novoStatus);
        }

        private async Task<bool> SimularProcessamentoPagamentoAsync(Pagamento pagamento)
        {
            await Task.Delay(1000);

            return pagamento.MetodoPagamento switch
            {
                "Cartao" => Random.Shared.Next(100) > 10,
                "PIX" => Random.Shared.Next(100) > 5,
                "Boleto" => true,
                "TransferenciaBancaria" => Random.Shared.Next(100) > 15,
                _ => false
            };
        }

        private async Task<bool> SimularEstornoAsync(Pagamento pagamento)
        {
            await Task.Delay(800);
            return Random.Shared.Next(100) > 5;
        }

        public async Task<List<PagamentoComReservaDto>> ObterTodosPagamentosAsync()
        {
            var pagamentos = await _context.Pagamentos
                .Include(p => p.Reserva)
                    .ThenInclude(r => r.Usuario)
                .OrderByDescending(p => p.DataPagamento)
                .ToListAsync();

            return _mapper.Map<List<PagamentoComReservaDto>>(pagamentos);
        }

       

    }
}

