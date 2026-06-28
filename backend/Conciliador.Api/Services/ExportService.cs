using ClosedXML.Excel;
using Conciliador.Api.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Conciliador.Api.Services;

public class ExportService
{
    private static string Rotulo(StatusConciliacao s) => s switch
    {
        StatusConciliacao.Conciliado => "Conciliado",
        StatusConciliacao.Divergencia => "Divergência",
        StatusConciliacao.ProvavelMatch => "Provável",
        StatusConciliacao.SoEmA => "Só no Arquivo A",
        StatusConciliacao.SoEmB => "Só no Arquivo B",
        _ => s.ToString()
    };

    public byte[] GerarExcel(Conciliacao c)
    {
        using var wb = new XLWorkbook();

        var resumo = wb.Worksheets.Add("Resumo");
        var linhasResumo = new (string, object)[]
        {
            ("Arquivo A", c.NomeArquivoA),
            ("Arquivo B", c.NomeArquivoB),
            ("Linhas A", c.TotalLinhasA),
            ("Linhas B", c.TotalLinhasB),
            ("Conciliados", c.QtdConciliados),
            ("Divergências", c.QtdDivergencias),
            ("Prováveis", c.QtdProvaveis),
            ("Só no A", c.QtdSoEmA),
            ("Só no B", c.QtdSoEmB),
            ("Valor conciliado", c.ValorConciliado),
            ("Tolerância (dias)", c.ToleranciaDias),
        };
        for (var i = 0; i < linhasResumo.Length; i++)
        {
            resumo.Cell(i + 1, 1).Value = linhasResumo[i].Item1;
            resumo.Cell(i + 1, 1).Style.Font.Bold = true;
            resumo.Cell(i + 1, 2).Value = XLCellValue.FromObject(linhasResumo[i].Item2);
        }
        resumo.Columns().AdjustToContents();

        var sheet = wb.Worksheets.Add("Itens");
        var headers = new[] { "Status", "Data", "Descrição", "Documento", "Valor A", "Valor B", "Delta", "Similaridade" };
        for (var i = 0; i < headers.Length; i++)
        {
            sheet.Cell(1, i + 1).Value = headers[i];
            sheet.Cell(1, i + 1).Style.Font.Bold = true;
        }

        var row = 2;
        foreach (var it in c.Itens.OrderBy(i => i.Status))
        {
            sheet.Cell(row, 1).Value = Rotulo(it.Status);
            sheet.Cell(row, 2).Value = it.Data?.ToString("dd/MM/yyyy") ?? "";
            sheet.Cell(row, 3).Value = it.Descricao;
            sheet.Cell(row, 4).Value = it.Documento ?? "";
            if (it.ValorA.HasValue) sheet.Cell(row, 5).Value = it.ValorA.Value;
            if (it.ValorB.HasValue) sheet.Cell(row, 6).Value = it.ValorB.Value;
            if (it.Delta.HasValue) sheet.Cell(row, 7).Value = it.Delta.Value;
            if (it.Similaridade.HasValue) sheet.Cell(row, 8).Value = it.Similaridade.Value;
            row++;
        }
        sheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        wb.SaveAs(stream);
        return stream.ToArray();
    }

    public byte[] GerarPdf(Conciliacao c)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        var doc = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(22);
                page.DefaultTextStyle(x => x.FontSize(9));

                page.Header().Column(col =>
                {
                    col.Item().Text("Relatório de Conciliação").FontSize(16).Bold();
                    col.Item().Text($"{c.NomeArquivoA}  ×  {c.NomeArquivoB}").FontSize(10).FontColor(Colors.Grey.Darken1);
                    col.Item().PaddingTop(4).Text(
                        $"Conciliados: {c.QtdConciliados}   |   Divergências: {c.QtdDivergencias}   |   Prováveis: {c.QtdProvaveis}   |   Só A: {c.QtdSoEmA}   |   Só B: {c.QtdSoEmB}   |   Valor conciliado: {c.ValorConciliado:N2}")
                        .FontSize(10);
                });

                page.Content().PaddingTop(8).Table(table =>
                {
                    table.ColumnsDefinition(cols =>
                    {
                        cols.RelativeColumn(1.4f);
                        cols.RelativeColumn(1);
                        cols.RelativeColumn(2.6f);
                        cols.RelativeColumn(1.2f);
                        cols.RelativeColumn(1.1f);
                        cols.RelativeColumn(1.1f);
                        cols.RelativeColumn(1.1f);
                    });

                    table.Header(h =>
                    {
                        foreach (var t in new[] { "Status", "Data", "Descrição", "Documento", "Valor A", "Valor B", "Delta" })
                            h.Cell().Background(Colors.Grey.Lighten2).Padding(4).Text(t).Bold();
                    });

                    foreach (var it in c.Itens.OrderBy(i => i.Status))
                    {
                        table.Cell().Padding(4).Text(Rotulo(it.Status));
                        table.Cell().Padding(4).Text(it.Data?.ToString("dd/MM/yyyy") ?? "");
                        table.Cell().Padding(4).Text(it.Descricao);
                        table.Cell().Padding(4).Text(it.Documento ?? "");
                        table.Cell().Padding(4).Text(it.ValorA?.ToString("N2") ?? "");
                        table.Cell().Padding(4).Text(it.ValorB?.ToString("N2") ?? "");
                        table.Cell().Padding(4).Text(it.Delta is null or 0 ? "" : it.Delta.Value.ToString("N2"));
                    }
                });

                page.Footer().AlignRight().Text(t =>
                {
                    t.Span("Página ");
                    t.CurrentPageNumber();
                    t.Span(" de ");
                    t.TotalPages();
                });
            });
        });

        return doc.GeneratePdf();
    }
}
