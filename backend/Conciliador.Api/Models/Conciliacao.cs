namespace Conciliador.Api.Models;

public class Conciliacao
{
    public int Id { get; set; }
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

    public string NomeArquivoA { get; set; } = string.Empty;
    public string NomeArquivoB { get; set; } = string.Empty;

    public int TotalLinhasA { get; set; }
    public int TotalLinhasB { get; set; }

    public int QtdConciliados { get; set; }
    public int QtdDivergencias { get; set; }
    public int QtdProvaveis { get; set; }
    public int QtdSoEmA { get; set; }
    public int QtdSoEmB { get; set; }

    public decimal ValorConciliado { get; set; }
    public int ToleranciaDias { get; set; }

    public ICollection<ItemConciliacao> Itens { get; set; } = new List<ItemConciliacao>();
}
