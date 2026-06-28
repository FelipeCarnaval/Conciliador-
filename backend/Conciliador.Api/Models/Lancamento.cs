namespace Conciliador.Api.Models;

/// <summary>
/// Lançamento normalizado vindo de um dos arquivos (extrato ou sistema),
/// já com data/valor convertidos. Modelo de trabalho do motor de conciliação.
/// </summary>
public class Lancamento
{
    public int Indice { get; set; }
    public DateOnly? Data { get; set; }
    public decimal Valor { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public string? Documento { get; set; }

    // Marcado quando o lançamento já foi casado, para evitar reuso (casamento 1-para-1).
    public bool Casado { get; set; }
}
