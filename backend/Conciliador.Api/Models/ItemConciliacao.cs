namespace Conciliador.Api.Models;

public class ItemConciliacao
{
    public int Id { get; set; }
    public int ConciliacaoId { get; set; }
    public Conciliacao? Conciliacao { get; set; }

    public StatusConciliacao Status { get; set; }

    public DateOnly? Data { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public string? Documento { get; set; }

    public decimal? ValorA { get; set; }
    public decimal? ValorB { get; set; }
    public decimal? Delta { get; set; }

    // Confiança do casamento fuzzy (0-100); nulo para casamentos exatos / sobras.
    public int? Similaridade { get; set; }
}
