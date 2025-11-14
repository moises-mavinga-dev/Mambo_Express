using Api_AgViagem.Models.Dto;
using Api_AgViagem.Models.Entidades;
using Api_AgViagem.Servicos.Repositorio.Interface;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api_AgViagem.Controllers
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

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PagamentoDto>>> Listar()
        {
            var PagamentoDomin =   await _pagamento.ListarPagamento();
            var pagamentodto = _mapper.Map<List<PagamentoDto>>(PagamentoDomin);
            
            return Ok(pagamentodto);
        }

        [HttpGet]
        [Route("{id:guid}")]
        public async Task<ActionResult<PagamentoDto>> ListarId([FromRoute] Guid id)
        {
            var PagamentoDomin= await _pagamento.ListaPagamentoId(id);
            if (PagamentoDomin == null)
            {
                return NoContent();
            }
            var pagamentodto = _mapper.Map<PagamentoDto>(PagamentoDomin);
            return Ok(pagamentodto);
        }


        [HttpPost]
        public async Task<ActionResult<PagamentoDto>> Adicionar([FromForm] CrearPagamentoDto pagamentodto)
        {
            var pagamentoDomin = _mapper.Map<Pagamento>(pagamentodto);

            pagamentoDomin = await _pagamento.CriarPagamento(pagamentoDomin);

            var Pagamentodto = _mapper.Map<PagamentoDto>(pagamentoDomin);

            return CreatedAtAction(nameof(ListarId), new { id = Pagamentodto.Id }, Pagamentodto);
        }
        

        [HttpPut]
        [Route("{id:guid}")]
        public async Task<ActionResult<PagamentoDto>> Atualizar([FromRoute] Guid id, [FromForm] AtualizarPagamentoDto pagamentodto )
        {
            var pagamentoDomin = _mapper.Map<Pagamento>(pagamentodto);
            pagamentoDomin = await _pagamento.AtualizarPagamento(id, pagamentoDomin);

            var Pagamentodto = _mapper.Map<PagamentoDto>(pagamentoDomin);

            return Ok(Pagamentodto);
        }

        [HttpDelete]
        [Route("{id:guid}")]
        public async Task<ActionResult<PagamentoDto>> Delete([FromRoute] Guid id)
        {
            var PagamentoDomin = await _pagamento.ListaPagamentoId(id);
            if (PagamentoDomin == null)
            {
                return NoContent();
            }
            var pagamentodto = _mapper.Map<PagamentoDto>(PagamentoDomin);

            return Ok(pagamentodto);
        }
    }
}
