using Mambo_Express.ApiVigValidacao;
using Mambo_Express.Models.Dto;
using Mambo_Express.Models.Entidades;
using Mambo_Express.Servicos.Repositorio.Interface;
using AutoMapper;
using Catel.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Mambo_Express.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
  
   // [ValidacaoModeloAtributo]
    
    public class PacoteController : ControllerBase
    {
        private readonly IPacote _pacote;
        private readonly IMapper _mapper;

        public PacoteController(IPacote pacote, IMapper mapper)
        {
            _pacote = pacote;
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PacoteDto>>> Listar()
        {
            var ListDomin = await _pacote.ListarPacoteAsync();
            var ListPacoteDto = _mapper.Map<List<PacoteDto>>(ListDomin);
            
            return Ok(ListPacoteDto);
        }

        [HttpGet]
        [Route("{id:guid}")]
        public async Task<ActionResult<PacoteDto>> ListaId([FromRoute] Guid id)
        {
            var PacoteDomin = await _pacote.ListaPaccoteIdAsync(id);
            if (PacoteDomin == null)
            {
                return BadRequest();
            }

            var PacoteDto = _mapper.Map<PacoteDto>(PacoteDomin);
            return Ok(PacoteDto);
        }


        [HttpPost]
        public async Task<ActionResult<PacoteDto>> Adicioanar([FromBody] CriarPacoteDto pacoteDto)
        {
            var PacoteDomin = _mapper.Map<Pacote>(pacoteDto);

            PacoteDomin = await _pacote.CriaPacoteAsync(PacoteDomin);
            var Pacotedto = _mapper.Map<PacoteDto>(PacoteDomin);

            return CreatedAtAction(nameof(ListaId), new { id = Pacotedto.Id }, Pacotedto);
        }


        [HttpPut]
        [Route("{id:guid}")]
        public async Task<ActionResult<PacoteDto>> Atualizar([FromRoute] Guid id, [FromBody] AtualizarPacoteDto pacoteDto)
        {
            var pacoteDomin = _mapper.Map<Pacote>(pacoteDto);

            pacoteDomin = await _pacote.AtualizarPacoteAsync(id, pacoteDomin);
            if (pacoteDomin == null)
            {
                return BadRequest();
            }


            var pacotedto = _mapper.Map<PacoteDto>(pacoteDomin);
            return Ok(pacotedto);
        }

        [HttpDelete]
        [Route("{id:guid}")]
        public async Task<ActionResult<PacoteDto>>Eliminar([FromRoute] Guid id)
        {
            var pacoteId= await _pacote.DeletePacoteAsync(id);
            if (pacoteId == null)
            {
                return BadRequest();
            }

            var PacoteDto = _mapper.Map<Usuario>(pacoteId);
            return Ok(PacoteDto);
        }
    }
}
