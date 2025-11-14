using Api_AgViagem.Models.Entidades;
using Api_AgViagem.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace Api_AgViagem.Models.Dto
{
    public class PagamentoDto
    {

        public Guid Id { get; set; } 
        public Guid ReservaId { get; set; }
        public decimal Valor { get; set; }
        public string MetodoPagamento { get; set; } = "Cartao";
        [Required]
        [DataType(DataType.Date)]
        public DateTime DataPagamento { get; set; } = DateTime.Now;
       
        public StatuPagamento Status { get; set; }

    }
}
