using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using ResPro.Api.Constantes;
using ResPro.Api.DTOs.A_SistemaUsuarios;
using ResPro.Api.Services.A_SistemaUsuarios;

namespace ResPro.Api.Controllers.A_SistemaUsuarios;

[ApiController]
[Route(RotasApi.Empresas)]
[Authorize(Roles = "ADMINISTRADOR")]
public class SolicitacaoCadastroController : ControllerBase
{
    private readonly SolicitacaoCadastroService _service;
    private readonly ILogger<SolicitacaoCadastroController> _logger;

    public SolicitacaoCadastroController(
        SolicitacaoCadastroService service,
        ILogger<SolicitacaoCadastroController> logger)
    {
        _service = service;
        _logger = logger;
    }

    // ==========================================
    // POST - CADASTRAR SOLICITAÇÃO
    // ACESSO PÚBLICO
    // ==========================================

    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> Cadastrar(
        [FromBody] SolicitacaoCadastroDTO dados)
    {
        try
        {
            int idEmpresa = await _service.CadastrarAsync(dados);

            return StatusCode(201, new
            {
                mensagem = "Solicitação cadastrada com sucesso!",
                idEmpresa = idEmpresa,
                situacao = "PENDENTE"
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                mensagem = ex.Message
            });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new
            {
                mensagem = ex.Message
            });
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Erro ao salvar solicitação.");

            return StatusCode(500, new
            {
                mensagem =
                    "Não foi possível salvar a solicitação no banco de dados."
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao cadastrar solicitação.");

            return StatusCode(500, new
            {
                mensagem = "Erro interno ao cadastrar solicitação."
            });
        }
    }

    // ==========================================
    // GET - LISTAR SOLICITAÇÕES
    // SOMENTE ADMINISTRADOR
    // ==========================================

    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        try
        {
            var solicitacoes = await _service.ListarAsync();

            return Ok(solicitacoes);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao listar solicitações.");

            return StatusCode(500, new
            {
                mensagem = "Não foi possível listar as solicitações."
            });
        }
    }

    // ==========================================
    // GET - BUSCAR SOLICITAÇÃO POR ID
    // SOMENTE ADMINISTRADOR
    // ==========================================

    [HttpGet("{id:int}")]
    public async Task<IActionResult> BuscarPorId(int id)
    {
        try
        {
            var solicitacao =
                await _service.BuscarPorIdAsync(id);

            if (solicitacao == null)
            {
                return NotFound(new
                {
                    mensagem = "Solicitação não encontrada."
                });
            }

            return Ok(solicitacao);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao buscar solicitação.");

            return StatusCode(500, new
            {
                mensagem = "Não foi possível consultar a solicitação."
            });
        }
    }

    // ==========================================
    // PATCH - APROVAR SOLICITAÇÃO
    // SOMENTE ADMINISTRADOR
    // ==========================================

    [HttpPatch("{id:int}/aprovar")]
    public async Task<IActionResult> Aprovar(int id)
    {
        try
        {
            await _service.AprovarAsync(id);

            return Ok(new
            {
                mensagem = "Empresa aprovada com sucesso!",
                idEmpresa = id,
                situacao = "APROVADA"
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new
            {
                mensagem = ex.Message
            });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new
            {
                mensagem = ex.Message
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao aprovar solicitação.");

            return StatusCode(500, new
            {
                mensagem = "Não foi possível aprovar a empresa."
            });
        }
    }

    // ==========================================
    // PATCH - REPROVAR SOLICITAÇÃO
    // SOMENTE ADMINISTRADOR
    // ==========================================

    [HttpPatch("{id:int}/reprovar")]
    public async Task<IActionResult> Reprovar(int id)
    {
        try
        {
            await _service.ReprovarAsync(id);

            return Ok(new
            {
                mensagem = "Solicitação reprovada com sucesso!",
                idEmpresa = id,
                situacao = "REPROVADA"
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new
            {
                mensagem = ex.Message
            });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new
            {
                mensagem = ex.Message
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao reprovar solicitação.");

            return StatusCode(500, new
            {
                mensagem = "Não foi possível reprovar a solicitação."
            });
        }
    }

    // ==========================================
    // PATCH - SUSPENDER EMPRESA
    // SOMENTE ADMINISTRADOR
    // ==========================================

    [HttpPatch("{id:int}/suspender")]
    public async Task<IActionResult> Suspender(int id)
    {
        try
        {
            await _service.SuspenderAsync(id);

            return Ok(new
            {
                mensagem = "Empresa suspensa com sucesso!",
                idEmpresa = id,
                situacao = "APROVADA",
                ativo = false
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new
            {
                mensagem = ex.Message
            });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new
            {
                mensagem = ex.Message
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao suspender empresa.");

            return StatusCode(500, new
            {
                mensagem = "Não foi possível suspender a empresa."
            });
        }
    }

    // ==========================================
    // PATCH - REATIVAR EMPRESA
    // SOMENTE ADMINISTRADOR
    // ==========================================

    [HttpPatch("{id:int}/reativar")]
    public async Task<IActionResult> Reativar(int id)
    {
        try
        {
            await _service.ReativarAsync(id);

            return Ok(new
            {
                mensagem = "Empresa reativada com sucesso!",
                idEmpresa = id,
                situacao = "APROVADA",
                ativo = true
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new
            {
                mensagem = ex.Message
            });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new
            {
                mensagem = ex.Message
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao reativar empresa.");

            return StatusCode(500, new
            {
                mensagem = "Não foi possível reativar a empresa."
            });
        }
    }

    // ==========================================
    // PATCH - REABRIR SOLICITAÇÃO
    // SOMENTE ADMINISTRADOR
    // ==========================================

    [HttpPatch("{id:int}/reabrir")]
    public async Task<IActionResult> Reabrir(int id)
    {
        try
        {
            await _service.ReabrirAsync(id);

            return Ok(new
            {
                mensagem = "Solicitação reaberta com sucesso!",
                idEmpresa = id,
                situacao = "PENDENTE",
                ativo = false
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new
            {
                mensagem = ex.Message
            });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new
            {
                mensagem = ex.Message
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao reabrir solicitação.");

            return StatusCode(500, new
            {
                mensagem = "Não foi possível reabrir a solicitação."
            });
        }
    }
}