using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Conciliador.Api.Controllers;

/// <summary>
/// Serve os arquivos de amostra para o usuário testar a conciliação imediatamente.
/// </summary>
[ApiController]
[Authorize]
[Route("api/exemplo")]
public class ExemploController : ControllerBase
{
    private readonly IWebHostEnvironment _env;

    public ExemploController(IWebHostEnvironment env)
    {
        _env = env;
    }

    [HttpGet("a")]
    public IActionResult ArquivoA() => Servir("extrato.csv");

    [HttpGet("b")]
    public IActionResult ArquivoB() => Servir("lancamentos.csv");

    private IActionResult Servir(string nome)
    {
        var caminho = Path.Combine(_env.ContentRootPath, "Exemplos", nome);
        if (!System.IO.File.Exists(caminho)) return NotFound();
        var bytes = System.IO.File.ReadAllBytes(caminho);
        return File(bytes, "text/csv", nome);
    }
}
