using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using ClosedXML.Excel;
using Conciliador.Api.Models;
using Conciliador.Api.Models.Dtos;

namespace Conciliador.Api.Services;

/// <summary>
/// Lê arquivos CSV / Excel / OFX e os converte em lançamentos normalizados.
/// Faz auto-detecção de colunas e parsing de números/datas no padrão brasileiro.
/// </summary>
public class ParserService
{
    public PreviewArquivo Preview(IFormFile arquivo)
    {
        var (colunas, linhas) = LerLinhas(arquivo);
        var amostra = linhas.Take(5).ToList();
        return new PreviewArquivo(colunas, amostra);
    }

    public List<Lancamento> Ler(IFormFile arquivo, MapeamentoColuna? mapa)
    {
        var (colunas, linhas) = LerLinhas(arquivo);
        var m = mapa ?? AutoDetectar(colunas);

        // Se o mapeamento recebido vier incompleto, completa com auto-detecção.
        var auto = AutoDetectar(colunas);
        var colData = string.IsNullOrWhiteSpace(m.Data) ? auto.Data : m.Data;
        var colValor = string.IsNullOrWhiteSpace(m.Valor) ? auto.Valor : m.Valor;
        var colDesc = string.IsNullOrWhiteSpace(m.Descricao) ? auto.Descricao : m.Descricao;
        var colDoc = string.IsNullOrWhiteSpace(m.Documento) ? auto.Documento : m.Documento;

        var lancamentos = new List<Lancamento>();
        var indice = 0;
        foreach (var linha in linhas)
        {
            var valorStr = colValor is not null && linha.TryGetValue(colValor, out var v) ? v : null;
            if (!TentarParseValor(valorStr, out var valor)) continue; // linha sem valor numérico é ignorada

            DateOnly? data = null;
            if (colData is not null && linha.TryGetValue(colData, out var dStr) && TentarParseData(dStr, out var d))
                data = d;

            var descricao = colDesc is not null && linha.TryGetValue(colDesc, out var ds) ? ds.Trim() : "";
            var documento = colDoc is not null && linha.TryGetValue(colDoc, out var doc) && !string.IsNullOrWhiteSpace(doc)
                ? doc.Trim()
                : null;

            lancamentos.Add(new Lancamento
            {
                Indice = indice++,
                Data = data,
                Valor = valor,
                Descricao = descricao,
                Documento = documento
            });
        }

        return lancamentos;
    }

    public MapeamentoColuna AutoDetectar(List<string> colunas)
    {
        // Comparação sem acento para casar "Histórico" com "histor", "Descrição" com "descr" etc.
        string? Achar(params string[] termos) =>
            colunas.FirstOrDefault(c => termos.Any(t => RemoverAcentos(c).Contains(t)));

        return new MapeamentoColuna(
            Data: Achar("data", "date", "dt", "vencimento", "compet"),
            Valor: Achar("valor", "value", "amount", "vlr", "montante", "credito", "debito", "pago", "faturad"),
            Descricao: Achar("descr", "histor", "memo", "name", "lancamento", "obs", "proced", "pacient", "benefic"),
            Documento: Achar("doc", "numero", "fitid", "referen", "nf", "guia", "conta", "senha")
        );
    }

    private static string RemoverAcentos(string texto)
    {
        var normalizado = (texto ?? "").Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder();
        foreach (var ch in normalizado)
            if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
                sb.Append(ch);
        return sb.ToString();
    }

    // ---------- Leitura bruta por tipo de arquivo ----------
    private (List<string> Colunas, List<Dictionary<string, string>> Linhas) LerLinhas(IFormFile arquivo)
    {
        var ext = Path.GetExtension(arquivo.FileName).ToLowerInvariant();
        return ext switch
        {
            ".xlsx" or ".xls" => LerExcel(arquivo),
            ".ofx" => LerOfx(arquivo),
            _ => LerCsv(arquivo),
        };
    }

    private (List<string>, List<Dictionary<string, string>>) LerCsv(IFormFile arquivo)
    {
        using var reader = new StreamReader(arquivo.OpenReadStream(), DetectarEncoding(arquivo));
        var conteudo = reader.ReadToEnd();
        var linhasTexto = conteudo.Replace("\r\n", "\n").Replace("\r", "\n").Split('\n', StringSplitOptions.RemoveEmptyEntries);
        if (linhasTexto.Length == 0) return (new(), new());

        var sep = DetectarSeparador(linhasTexto[0]);
        var colunas = DividirCsv(linhasTexto[0], sep).Select((c, i) => string.IsNullOrWhiteSpace(c) ? $"Coluna{i + 1}" : c.Trim()).ToList();

        var linhas = new List<Dictionary<string, string>>();
        foreach (var texto in linhasTexto.Skip(1))
        {
            var celulas = DividirCsv(texto, sep);
            var dict = new Dictionary<string, string>();
            for (var i = 0; i < colunas.Count; i++)
                dict[colunas[i]] = i < celulas.Count ? celulas[i].Trim() : "";
            linhas.Add(dict);
        }
        return (colunas, linhas);
    }

    private (List<string>, List<Dictionary<string, string>>) LerExcel(IFormFile arquivo)
    {
        using var stream = arquivo.OpenReadStream();
        using var wb = new XLWorkbook(stream);
        var ws = wb.Worksheets.First();
        var usado = ws.RangeUsed();
        if (usado is null) return (new(), new());

        var linhasXl = usado.RowsUsed().ToList();
        var header = linhasXl.First();
        var colunas = header.Cells().Select((c, i) =>
        {
            var t = c.GetString().Trim();
            return string.IsNullOrWhiteSpace(t) ? $"Coluna{i + 1}" : t;
        }).ToList();

        var linhas = new List<Dictionary<string, string>>();
        foreach (var row in linhasXl.Skip(1))
        {
            var dict = new Dictionary<string, string>();
            for (var i = 0; i < colunas.Count; i++)
                dict[colunas[i]] = row.Cell(i + 1).GetString().Trim();
            linhas.Add(dict);
        }
        return (colunas, linhas);
    }

    private (List<string>, List<Dictionary<string, string>>) LerOfx(IFormFile arquivo)
    {
        using var reader = new StreamReader(arquivo.OpenReadStream(), DetectarEncoding(arquivo));
        var conteudo = reader.ReadToEnd();

        var colunas = new List<string> { "data", "valor", "descricao", "documento" };
        var linhas = new List<Dictionary<string, string>>();

        foreach (Match bloco in Regex.Matches(conteudo, "<STMTTRN>(.*?)</STMTTRN>", RegexOptions.Singleline | RegexOptions.IgnoreCase))
        {
            var t = bloco.Groups[1].Value;
            string Tag(string nome)
            {
                var m = Regex.Match(t, $"<{nome}>([^<\r\n]*)", RegexOptions.IgnoreCase);
                return m.Success ? m.Groups[1].Value.Trim() : "";
            }

            var memo = Tag("MEMO");
            if (string.IsNullOrWhiteSpace(memo)) memo = Tag("NAME");

            linhas.Add(new Dictionary<string, string>
            {
                ["data"] = Tag("DTPOSTED"),
                ["valor"] = Tag("TRNAMT"),
                ["descricao"] = memo,
                ["documento"] = string.IsNullOrWhiteSpace(Tag("CHECKNUM")) ? Tag("FITID") : Tag("CHECKNUM"),
            });
        }
        return (colunas, linhas);
    }

    // ---------- Helpers de parsing ----------
    public static bool TentarParseValor(string? texto, out decimal valor)
    {
        valor = 0;
        if (string.IsNullOrWhiteSpace(texto)) return false;

        var s = texto.Trim().Replace("R$", "").Replace(" ", "");
        var negativo = s.StartsWith("(") && s.EndsWith(")");
        s = s.Trim('(', ')');

        // Normaliza separadores: se tem vírgula, ela é o decimal (pt-BR) e ponto é milhar.
        if (s.Contains(','))
            s = s.Replace(".", "").Replace(",", ".");

        if (!decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out valor))
            return false;

        if (negativo) valor = -Math.Abs(valor);
        return true;
    }

    private static readonly string[] FormatosData =
    {
        "dd/MM/yyyy", "d/M/yyyy", "yyyy-MM-dd", "dd-MM-yyyy", "ddMMyyyy",
        "yyyyMMdd", "dd/MM/yy", "yyyy/MM/dd"
    };

    public static bool TentarParseData(string? texto, out DateOnly data)
    {
        data = default;
        if (string.IsNullOrWhiteSpace(texto)) return false;

        var s = texto.Trim();
        // OFX: DTPOSTED costuma vir como 20260115 ou 20260115120000[-3:BRT]
        if (s.Length >= 8 && s.Take(8).All(char.IsDigit))
            s = s.Substring(0, 8);

        foreach (var f in FormatosData)
            if (DateOnly.TryParseExact(s, f, CultureInfo.InvariantCulture, DateTimeStyles.None, out data))
                return true;

        return DateOnly.TryParse(s, new CultureInfo("pt-BR"), DateTimeStyles.None, out data);
    }

    private static char DetectarSeparador(string header)
    {
        var ponto = header.Count(c => c == ';');
        var virgula = header.Count(c => c == ',');
        var tab = header.Count(c => c == '\t');
        if (tab >= ponto && tab >= virgula && tab > 0) return '\t';
        return ponto >= virgula ? ';' : ',';
    }

    // Split de CSV respeitando aspas duplas.
    private static List<string> DividirCsv(string linha, char sep)
    {
        var resultado = new List<string>();
        var sb = new StringBuilder();
        var dentroAspas = false;
        for (var i = 0; i < linha.Length; i++)
        {
            var ch = linha[i];
            if (ch == '"')
            {
                if (dentroAspas && i + 1 < linha.Length && linha[i + 1] == '"') { sb.Append('"'); i++; }
                else dentroAspas = !dentroAspas;
            }
            else if (ch == sep && !dentroAspas)
            {
                resultado.Add(sb.ToString());
                sb.Clear();
            }
            else sb.Append(ch);
        }
        resultado.Add(sb.ToString());
        return resultado;
    }

    private static Encoding DetectarEncoding(IFormFile arquivo)
    {
        // CSVs brasileiros frequentemente vêm em Windows-1252; UTF-8 é o padrão moderno.
        return Encoding.UTF8;
    }
}
