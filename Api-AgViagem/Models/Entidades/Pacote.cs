namespace Api_AgViagem.Models.Entidades
{
    public class Pacote
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string NomePacote { get; set; } = default!;
        public string Descricao {get; set; }
        public decimal PrecoPorPessoa {  get; set; }
        public int Duracao { get; set; }
        public int VagasDisponiveis { get; set; }
        public Guid DestinoId { get; set; }
        public Destino Destino { get; set; } = default!;
        public ICollection<Reserva> Reservas { get; set; }=new List<Reserva>();
    }
}
