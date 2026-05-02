public class PacoteDto
{
    public Guid Id { get; set; }

    public string NomePacote { get; set; } = default!;
    public string Descricao { get; set; } = default!;
    public decimal Preco { get; set; }
    public int Duracao { get; set; }
    public int VagasDisponiveis { get; set; }

    public Guid DestinoId { get; set; }
    public string NomeCidade { get; set; } = default!;
}
