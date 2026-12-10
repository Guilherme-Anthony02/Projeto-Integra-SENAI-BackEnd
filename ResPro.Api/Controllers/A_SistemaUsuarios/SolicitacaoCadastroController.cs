
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ResPro.Api.DTOs.A_SistemaUsuarios;
using ResPro.Api.Services.A_SistemaUsuarios;

namespace ResPro.Api.Controllers.A_SistemaUsuarios;

[ApiController]
[Route("api/[controller]")]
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

    // POST: api/SolicitacaoCadastro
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
                mensagem = "Não foi possível salvar a solicitação no banco de dados."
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
}
