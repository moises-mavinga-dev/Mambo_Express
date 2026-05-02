namespace Mambo_Express.Models.Dto
{
    public class ConsultarStatusDto
    {
        public Guid PagamentoId { get; set; }
        public string Status { get; set; } = string.Empty;
        public int StatusCodigo { get; set; }
        public string StatusDescricao { get; set; } = string.Empty;
        public string CodigoTransacao { get; set; } = string.Empty;
        public DateTime DataConsulta { get; set; }
        public bool PodeEstornar { get; set; }
        public bool PodeConfirmar { get; set; }
        public bool PodeCancelar { get; set; }
    }
}
