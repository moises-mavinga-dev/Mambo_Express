using Api_AgViagem.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace Api_AgViagem.Models.Entidades
{


    public class CriarPagamentoDto { 
        public Guid ReservaId { get; set; }
        public decimal Valor { get; set; }
        public string MetodoPagamento { get; set; } = "Cartao";
    }
}
