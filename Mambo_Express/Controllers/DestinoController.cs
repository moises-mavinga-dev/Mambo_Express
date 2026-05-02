using Mambo_Express.ApiVigValidacao;
using Mambo_Express.Data;
using Mambo_Express.Models.Dto;
using Mambo_Express.Models.Entidades;
using Mambo_Express.Servicos.Repositorio.Interface;
using AutoMapper;
using Catel.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Mambo_Express.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors("AllowAngular")]


    public class DestinoController : ControllerBase
    {
        private readonly IDestino _destino;
        private readonly IMapper _mapper;

        public DestinoController(IDestino destino, IMapper mapper)
        {
            _destino = destino;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<DestinoDto>>> Listar()
        {
            var listadestinoDomin = await _destino.ListarDestinoAsync();
            if (listadestinoDomin == null)
            {
                return NotFound();
            }
           
           
            return Ok(_mapper.Map<List<DestinoDto>>(listadestinoDomin));
        }

        [HttpGet]
        [Route("{id:guid}")]
        [ValidacaoModeloAtributo]
        public async Task<ActionResult<DestinoDto>> ListarId([FromRoute] Guid id)
        {
            var destinoDomin = await _destino.ListarDestinoIdAsync(id);
            if (destinoDomin == null)
            {
                return NotFound();
            }
           
            return Ok(_mapper.Map<DestinoDto>(destinoDomin));

        }

        [HttpPost]
        [ValidacaoModeloAtributo]
        public async Task<ActionResult<DestinoDto>> Adicionar([FromBody] CriarDestinoDto   destinoDto)
        {
            var destinoDomin = _mapper.Map<Destino>(destinoDto);
           

            destinoDomin = await _destino.CriarDestinoAsync(destinoDomin);
            var destinodto = _mapper.Map<DestinoDto>(destinoDomin);
            return CreatedAtAction(nameof(ListarId),new {id=destinodto.Id},destinodto);
        }

        [HttpPut]
        [Route("{id:guid}")]
        [ValidacaoModeloAtributo]
        public async Task<ActionResult<Destino>> Atualizar([FromRoute] Guid id,[FromBody] AtualizarDestinoDto destinoDto)
        {
            var destinoDomin = _mapper.Map<Destino>(destinoDto);

            destinoDomin = await _destino.AtualizaDestinoAsync(id,destinoDomin);

            var DestinoDto = _mapper.Map<DestinoDto>(destinoDomin);
            return Ok(DestinoDto);
        }

        [HttpDelete]
        [Route("{id:guid}")]
        [ValidacaoModeloAtributo]
        public async Task<ActionResult<DestinoDto>> Eliminar(Guid id)
        {
            var destinoDomin = await _destino.DeleteDestinoAsync(id);
            if (destinoDomin == null)
            {
                return NoContent();
            }
            var DestinoDto = _mapper.Map<DestinoDto>(destinoDomin);

            return Ok(DestinoDto);
        }
    }
}
