namespace Mambo_Express.Models.Entidades
{
    public class Destino
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string NomeCidade { get; set; }
        public string Pais{  get; set; }
        public string? Descricao {  get; set; }
        public string? Imagem    { get; set; }
        public ICollection<Pacote> Pacotes { get; set; }= new List<Pacote>();
    }
}
