namespace Api_AgViagem.Models.Dto
{
    public class PacoteReservaDto
    {
        public Guid Id { get; set; }
        public string NomePacote { get; set; }
        public string NomeCidade { get; set; }
        public decimal Preco { get; set; }
    }
}
