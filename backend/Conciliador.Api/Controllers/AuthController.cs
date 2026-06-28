using Conciliador.Api.Models.Dtos;
using Conciliador.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Conciliador.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly JwtService _jwtService;
    private readonly IConfiguration _config;

    public AuthController(JwtService jwtService, IConfiguration config)
    {
        _jwtService = jwtService;
        _config = config;
    }

    [HttpPost("login")]
    public ActionResult<LoginResponse> Login(LoginRequest request)
    {
        var usuarioEsperado = _config["AdminUser:Usuario"];
        var senhaEsperada = _config["AdminUser:Senha"];

        if (request.Usuario != usuarioEsperado || request.Senha != senhaEsperada)
            return Unauthorized(new { mensagem = "Usuário ou senha inválidos." });

        var (token, expiraEm) = _jwtService.GerarToken(request.Usuario);
        return Ok(new LoginResponse(token, expiraEm));
    }
}
