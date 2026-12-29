using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ResPro.Api.Constantes;
using ResPro.Api.DTOs.A_SistemaUsuarios;
using ResPro.Api.Services.A_SistemaUsuarios;

namespace ResPro.Api.Controllers.A_SistemaUsuarios;

[ApiController]
[Route(RotasApi.Auth)]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        AuthService authService,
        ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(
        [FromBody] LoginDTO dados)
    {
        try
        {
            var resposta = await _authService.LoginAsync(dados);

            return Ok(resposta);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new
            {
                mensagem = ex.Message
            });
        }
        catch (InvalidOperationException ex)
        {
            return StatusCode(403, new
            {
                mensagem = ex.Message
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao realizar login.");

            return StatusCode(500, new
            {
                mensagem = "Erro interno ao realizar login."
            });
        }
    }
}