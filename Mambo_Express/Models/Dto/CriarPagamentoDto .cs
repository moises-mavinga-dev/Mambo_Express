using Mambo_Express.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace Mambo_Express.Models.Entidades
{


    public class CriarPagamentoDto { 
        public Guid ReservaId { get; set; }
        public decimal Valor { get; set; }
        public string MetodoPagamento { get; set; } = "Cartao";
    }
}
