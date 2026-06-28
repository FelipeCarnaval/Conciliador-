using System.Text.Json;
using Conciliador.Api.Data;
using Conciliador.Api.Models;
using Conciliador.Api.Models.Dtos;
using Conciliador.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Conciliador.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/conciliacao")]
public class ConciliacaoController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly ParserService _parser;
    private readonly ConciliacaoService _motor;
    private readonly ExportService _export;

    private static readonly JsonSerializerOptions JsonOpts = new() { PropertyNameCaseInsensitive = true };

    public ConciliacaoController(AppDbContext db, ParserService parser, ConciliacaoService motor, ExportService export)
    {
        _db = db;
        _parser = parser;
        _motor = motor;
        _export = export;
    }

    // Prévia das colunas de um arquivo (tela de mapeamento).
    [HttpPost("preview")]
    public ActionResult<PreviewArquivo> Preview(IFormFile arquivo)
    {
        if (arquivo is null || arquivo.Length == 0) return BadRequest(new { mensagem = "Arquivo vazio." });
        return Ok(_parser.Preview(arquivo));
    }

    // Conciliação de dois arquivos. Mapeamentos são opcionais (auto-detecta se ausentes).
    [HttpPost]
    public async Task<ActionResult<ResultadoConciliacao>> Conciliar(
        [FromForm] IFormFile arquivoA,
        [FromForm] IFormFile arquivoB,
        [FromForm] string? mapeamentoA,
        [FromForm] string? mapeamentoB,
        [FromForm] int toleranciaDias = 2)
    {
        if (arquivoA is null || arquivoB is null || arquivoA.Length == 0 || arquivoB.Length == 0)
            return BadRequest(new { mensagem = "Envie os dois arquivos." });

        var mapaA = Desserializar(mapeamentoA);
        var mapaB = Desserializar(mapeamentoB);

        var lancamentosA = _parser.Ler(arquivoA, mapaA);
        var lancamentosB = _parser.Ler(arquivoB, mapaB);

        var resultado = _motor.Conciliar(lancamentosA, lancamentosB, toleranciaDias);
        resultado.NomeArquivoA = arquivoA.FileName;
        resultado.NomeArquivoB = arquivoB.FileName;

        _db.Conciliacoes.Add(resultado);
        await _db.SaveChangesAsync();

        return Ok(MapearResultado(resultado));
    }

    [HttpGet]
    public async Task<ActionResult<List<ResumoConciliacao>>> Historico()
    {
        var lista = await _db.Conciliacoes
            .OrderByDescending(c => c.CriadoEm)
            .Take(50)
            .ToListAsync();
        return Ok(lista.Select(MapearResumo).ToList());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ResultadoConciliacao>> Detalhe(int id)
    {
        var c = await _db.Conciliacoes.Include(x => x.Itens).FirstOrDefaultAsync(x => x.Id == id);
        return c is null ? NotFound() : Ok(MapearResultado(c));
    }

    [HttpGet("{id:int}/export/excel")]
    public async Task<IActionResult> ExportExcel(int id)
    {
        var c = await _db.Conciliacoes.Include(x => x.Itens).FirstOrDefaultAsync(x => x.Id == id);
        if (c is null) return NotFound();
        return File(_export.GerarExcel(c), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "conciliacao.xlsx");
    }

    [HttpGet("{id:int}/export/pdf")]
    public async Task<IActionResult> ExportPdf(int id)
    {
        var c = await _db.Conciliacoes.Include(x => x.Itens).FirstOrDefaultAsync(x => x.Id == id);
        if (c is null) return NotFound();
        return File(_export.GerarPdf(c), "application/pdf", "conciliacao.pdf");
    }

    // ---------- Helpers ----------
    private static MapeamentoColuna? Desserializar(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return null;
        try { return JsonSerializer.Deserialize<MapeamentoColuna>(json, JsonOpts); }
        catch { return null; }
    }

    private static ResumoConciliacao MapearResumo(Conciliacao c) => new(
        c.Id, c.CriadoEm, c.NomeArquivoA, c.NomeArquivoB,
        c.TotalLinhasA, c.TotalLinhasB,
        c.QtdConciliados, c.QtdDivergencias, c.QtdProvaveis, c.QtdSoEmA, c.QtdSoEmB,
        c.ValorConciliado, c.ToleranciaDias,
        c.TotalLinhasA > 0 ? Math.Round((double)c.QtdConciliados / c.TotalLinhasA * 100, 1) : 0
    );

    private static ResultadoConciliacao MapearResultado(Conciliacao c)
    {
        var itens = c.Itens
            .OrderBy(i => i.Status)
            .Select(i => new ItemDto(
                i.Status.ToString(),
                i.Data?.ToString("dd/MM/yyyy"),
                i.Descricao,
                i.Documento,
                i.ValorA,
                i.ValorB,
                i.Delta,
                i.Similaridade
            ))
            .ToList();
        return new ResultadoConciliacao(MapearResumo(c), itens);
    }
}
