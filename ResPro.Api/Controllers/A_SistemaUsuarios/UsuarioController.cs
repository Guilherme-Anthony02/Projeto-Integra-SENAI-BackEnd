using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using System.Security.Claims;

using ResPro.Api.Constantes;
using ResPro.Api.DTOs.A_SistemaUsuarios;
using ResPro.Api.Services.A_SistemaUsuarios;

namespace ResPro.Api.Controllers.A_SistemaUsuarios;

[ApiController]
[Route(RotasApi.Usuarios)]
[Authorize(Roles = "GESTOR")]
public class UsuarioController : ControllerBase
{
    private readonly UsuarioService _usuarioService;
    private readonly ILogger<UsuarioController> _logger;

    public UsuarioController(
        UsuarioService usuarioService,
        ILogger<UsuarioController> logger)
    {
        _usuarioService = usuarioService;
        _logger = logger;
    }

    // ==========================================
    // IDENTIFICAR GESTOR PELO TOKEN JWT
    // ==========================================

    private int ObterIdGestor()
    {
        var idUsuario = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(idUsuario, out int id) || id <= 0)
        {
            throw new UnauthorizedAccessException(
                "Sessão inválida.");
        }

        return id;
    }

    // ==========================================
    // LISTAR FUNCIONÁRIOS
    // ==========================================

    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        try
        {
            int idGestor = ObterIdGestor();

            var funcionarios =
                await _usuarioService.ListarAsync(idGestor);

            return Ok(funcionarios);
        }
        catch (Exception ex)
        {
            return TratarErro(ex);
        }
    }

    // ==========================================
    // BUSCAR FUNCIONÁRIO POR ID
    // ==========================================

    [HttpGet("{id:int}")]
    public async Task<IActionResult> BuscarPorId(int id)
    {
        try
        {
            int idGestor = ObterIdGestor();

            var funcionario =
                await _usuarioService.BuscarPorIdAsync(
                    idGestor,
                    id);

            return Ok(funcionario);
        }
        catch (Exception ex)
        {
            return TratarErro(ex);
        }
    }

    // ==========================================
    // CADASTRAR FUNCIONÁRIO
    // ==========================================

    [HttpPost]
    public async Task<IActionResult> Cadastrar(
        [FromBody] UsuarioCadastroDTO dados)
    {
        try
        {
            int idGestor = ObterIdGestor();

            var funcionario =
                await _usuarioService.CadastrarAsync(
                    idGestor,
                    dados);

            return CreatedAtAction(
                nameof(BuscarPorId),
                new { id = funcionario.IdUsuario },
                funcionario);
        }
        catch (Exception ex)
        {
            return TratarErro(ex);
        }
    }

    // ==========================================
    // ATUALIZAR FUNCIONÁRIO
    // ==========================================

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(
        int id,
        [FromBody] UsuarioAtualizacaoDTO dados)
    {
        try
        {
            int idGestor = ObterIdGestor();

            var funcionario =
                await _usuarioService.AtualizarAsync(
                    idGestor,
                    id,
                    dados);

            return Ok(funcionario);
        }
        catch (Exception ex)
        {
            return TratarErro(ex);
        }
    }

    // ==========================================
    // ALTERAR PERMISSÃO PARA ANUNCIAR
    // ==========================================

    [HttpPatch("{id:int}/permissao")]
    public async Task<IActionResult> AlterarPermissao(
        int id,
        [FromBody] UsuarioPermissaoDTO dados)
    {
        try
        {
            int idGestor = ObterIdGestor();

            var funcionario =
                await _usuarioService.AlterarPermissaoAsync(
                    idGestor,
                    id,
                    dados);

            return Ok(funcionario);
        }
        catch (Exception ex)
        {
            return TratarErro(ex);
        }
    }

    // ==========================================
    // ATIVAR OU DESATIVAR FUNCIONÁRIO
    // ==========================================

    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> AlterarStatus(
        int id,
        [FromBody] UsuarioStatusDTO dados)
    {
        try
        {
            int idGestor = ObterIdGestor();

            var funcionario =
                await _usuarioService.AlterarStatusAsync(
                    idGestor,
                    id,
                    dados);

            return Ok(funcionario);
        }
        catch (Exception ex)
        {
            return TratarErro(ex);
        }
    }

    // ==========================================
    // TRATAMENTO CENTRALIZADO DE ERROS
    // ==========================================

    private IActionResult TratarErro(Exception ex)
    {
        if (ex is UnauthorizedAccessException)
        {
            return StatusCode(403, new
            {
                mensagem = ex.Message
            });
        }

        if (ex is KeyNotFoundException)
        {
            return NotFound(new
            {
                mensagem = ex.Message
            });
        }

        if (ex is ArgumentException)
        {
            return BadRequest(new
            {
                mensagem = ex.Message
            });
        }

        if (ex is InvalidOperationException)
        {
            return Conflict(new
            {
                mensagem = ex.Message
            });
        }

        // Tratar CPF ou e-mail duplicado no MySQL,
        // inclusive em cadastros simultâneos.
        if (ex is DbUpdateException dbException &&
            dbException.InnerException is MySqlException mysqlException &&
            mysqlException.Number == 1062)
        {
            return Conflict(new
            {
                mensagem = "CPF ou e-mail já cadastrado."
            });
        }

        _logger.LogError(
            ex,
            "Erro ao gerenciar funcionários.");

        return StatusCode(500, new
        {
            mensagem = "Ocorreu um erro interno ao gerenciar funcionários."
        });
    }
}