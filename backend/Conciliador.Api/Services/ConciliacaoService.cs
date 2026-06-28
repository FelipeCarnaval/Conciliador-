using Conciliador.Api.Models;

namespace Conciliador.Api.Services;

/// <summary>
/// Motor de conciliação (sem IA). Cruza dois conjuntos de lançamentos em fases,
/// casando 1-para-1 (cada lançamento é usado uma única vez).
/// A = arquivo 1 (ex: extrato bancário) · B = arquivo 2 (ex: lançamentos do sistema).
/// </summary>
public class ConciliacaoService
{
    private const int LimiarFuzzy = 70;       // similaridade mínima p/ "provável match"
    private const int LimiarDivergencia = 85; // similaridade p/ considerar mesma transação com valor diferente

    public Conciliacao Conciliar(List<Lancamento> a, List<Lancamento> b, int toleranciaDias)
    {
        var itens = new List<ItemConciliacao>();

        // Fase 1 — casamento exato: mesmo valor e data dentro da tolerância.
        foreach (var la in a.Where(x => !x.Casado))
        {
            var lb = b.FirstOrDefault(x => !x.Casado && ValorIgual(la.Valor, x.Valor) && DataDentro(la, x, toleranciaDias));
            if (lb is null) continue;
            la.Casado = lb.Casado = true;
            itens.Add(ItemConciliado(la, lb));
        }

        // Fase 2 — por documento + valor igual.
        foreach (var la in a.Where(x => !x.Casado && !string.IsNullOrWhiteSpace(x.Documento)))
        {
            var lb = b.FirstOrDefault(x => !x.Casado && DocumentoIgual(la, x) && ValorIgual(la.Valor, x.Valor));
            if (lb is null) continue;
            la.Casado = lb.Casado = true;
            itens.Add(ItemConciliado(la, lb));
        }

        // Fase 3a — divergência por documento: mesmo documento, valor diferente.
        foreach (var la in a.Where(x => !x.Casado && !string.IsNullOrWhiteSpace(x.Documento)))
        {
            var lb = b.FirstOrDefault(x => !x.Casado && DocumentoIgual(la, x));
            if (lb is null) continue;
            la.Casado = lb.Casado = true;
            itens.Add(ItemDivergente(la, lb));
        }

        // Fase 3b — divergência por descrição+data: provável mesma transação com valor errado.
        foreach (var la in a.Where(x => !x.Casado))
        {
            var lb = b.FirstOrDefault(x =>
                !x.Casado && !ValorIgual(la.Valor, x.Valor) && DataDentro(la, x, toleranciaDias) &&
                Similaridade(la.Descricao, x.Descricao) >= LimiarDivergencia);
            if (lb is null) continue;
            la.Casado = lb.Casado = true;
            itens.Add(ItemDivergente(la, lb));
        }

        // Fase 4 — provável match (fuzzy): mesmo valor, janela de data maior, descrição parecida.
        var janelaFuzzy = toleranciaDias + 5;
        foreach (var la in a.Where(x => !x.Casado))
        {
            ItemConciliacao? melhor = null;
            Lancamento? alvo = null;
            var melhorSim = LimiarFuzzy;
            foreach (var lb in b.Where(x => !x.Casado && ValorIgual(la.Valor, x.Valor) && DataDentro(la, x, janelaFuzzy)))
            {
                var sim = Similaridade(la.Descricao, lb.Descricao);
                if (sim >= melhorSim)
                {
                    melhorSim = sim;
                    alvo = lb;
                    melhor = ItemProvavel(la, lb, sim);
                }
            }
            if (alvo is not null && melhor is not null)
            {
                la.Casado = alvo.Casado = true;
                itens.Add(melhor);
            }
        }

        // Fase 5 — sobras.
        foreach (var la in a.Where(x => !x.Casado))
            itens.Add(new ItemConciliacao { Status = StatusConciliacao.SoEmA, Data = la.Data, Descricao = la.Descricao, Documento = la.Documento, ValorA = la.Valor });
        foreach (var lb in b.Where(x => !x.Casado))
            itens.Add(new ItemConciliacao { Status = StatusConciliacao.SoEmB, Data = lb.Data, Descricao = lb.Descricao, Documento = lb.Documento, ValorB = lb.Valor });

        return MontarResumo(itens, a.Count, b.Count, toleranciaDias);
    }

    private static Conciliacao MontarResumo(List<ItemConciliacao> itens, int totalA, int totalB, int tol)
    {
        return new Conciliacao
        {
            TotalLinhasA = totalA,
            TotalLinhasB = totalB,
            ToleranciaDias = tol,
            QtdConciliados = itens.Count(i => i.Status == StatusConciliacao.Conciliado),
            QtdDivergencias = itens.Count(i => i.Status == StatusConciliacao.Divergencia),
            QtdProvaveis = itens.Count(i => i.Status == StatusConciliacao.ProvavelMatch),
            QtdSoEmA = itens.Count(i => i.Status == StatusConciliacao.SoEmA),
            QtdSoEmB = itens.Count(i => i.Status == StatusConciliacao.SoEmB),
            ValorConciliado = itens.Where(i => i.Status == StatusConciliacao.Conciliado).Sum(i => i.ValorA ?? 0),
            Itens = itens
        };
    }

    // ---------- Construtores de item ----------
    private static ItemConciliacao ItemConciliado(Lancamento a, Lancamento b) => new()
    {
        Status = StatusConciliacao.Conciliado,
        Data = a.Data ?? b.Data,
        Descricao = string.IsNullOrWhiteSpace(a.Descricao) ? b.Descricao : a.Descricao,
        Documento = a.Documento ?? b.Documento,
        ValorA = a.Valor,
        ValorB = b.Valor,
        Delta = 0
    };

    private static ItemConciliacao ItemDivergente(Lancamento a, Lancamento b) => new()
    {
        Status = StatusConciliacao.Divergencia,
        Data = a.Data ?? b.Data,
        Descricao = string.IsNullOrWhiteSpace(a.Descricao) ? b.Descricao : a.Descricao,
        Documento = a.Documento ?? b.Documento,
        ValorA = a.Valor,
        ValorB = b.Valor,
        Delta = Math.Round(a.Valor - b.Valor, 2)
    };

    private static ItemConciliacao ItemProvavel(Lancamento a, Lancamento b, int sim) => new()
    {
        Status = StatusConciliacao.ProvavelMatch,
        Data = a.Data ?? b.Data,
        Descricao = string.IsNullOrWhiteSpace(a.Descricao) ? b.Descricao : a.Descricao,
        Documento = a.Documento ?? b.Documento,
        ValorA = a.Valor,
        ValorB = b.Valor,
        Delta = Math.Round(a.Valor - b.Valor, 2),
        Similaridade = sim
    };

    // ---------- Comparadores ----------
    private static bool ValorIgual(decimal x, decimal y) => Math.Round(x, 2) == Math.Round(y, 2);

    private static bool DocumentoIgual(Lancamento a, Lancamento b) =>
        !string.IsNullOrWhiteSpace(a.Documento) && !string.IsNullOrWhiteSpace(b.Documento) &&
        a.Documento.Trim().Equals(b.Documento.Trim(), StringComparison.OrdinalIgnoreCase);

    private static bool DataDentro(Lancamento a, Lancamento b, int tolDias)
    {
        if (a.Data is null || b.Data is null) return true; // sem data, não restringe
        var diff = Math.Abs(a.Data.Value.DayNumber - b.Data.Value.DayNumber);
        return diff <= tolDias;
    }

    // ---------- Similaridade de texto (Levenshtein normalizado, 0-100) ----------
    public static int Similaridade(string s1, string s2)
    {
        var a = Normalizar(s1);
        var b = Normalizar(s2);
        if (a.Length == 0 && b.Length == 0) return 100;
        if (a.Length == 0 || b.Length == 0) return 0;

        var dist = Levenshtein(a, b);
        var maxLen = Math.Max(a.Length, b.Length);
        return (int)Math.Round((1.0 - (double)dist / maxLen) * 100);
    }

    private static string Normalizar(string s) =>
        string.Join(' ', (s ?? "").ToUpperInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries));

    private static int Levenshtein(string a, string b)
    {
        var d = new int[a.Length + 1, b.Length + 1];
        for (var i = 0; i <= a.Length; i++) d[i, 0] = i;
        for (var j = 0; j <= b.Length; j++) d[0, j] = j;

        for (var i = 1; i <= a.Length; i++)
            for (var j = 1; j <= b.Length; j++)
            {
                var custo = a[i - 1] == b[j - 1] ? 0 : 1;
                d[i, j] = Math.Min(Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1), d[i - 1, j - 1] + custo);
            }
        return d[a.Length, b.Length];
    }
}
