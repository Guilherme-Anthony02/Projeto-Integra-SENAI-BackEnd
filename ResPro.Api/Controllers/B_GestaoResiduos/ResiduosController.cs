using Microsoft.AspNetCore.Mvc;
using ResPro.Api.Constantes;
using ResPro.Api.DTOs.B_GestaoResiduos;
using ResPro.Api.Services.B_GestaoResiduos;
using ResPro.Api.Services.Imagens;

namespace ResPro.Api.Controllers.B_GestaoResiduos;

// Rota: /api/residuos
[ApiController]
[Route(RotasApi.Residuos)]
[Produces("application/json")]
public class ResiduosController : GestaoResiduosControllerBase
{
    private readonly IResiduoService _service;
    private readonly IImagemService _imagens;

    public ResiduosController(IResiduoService service, IImagemService imagens)
    {
        _service = service;
        _imagens = imagens;
    }

    // GET /api/residuos?idEmpresa=1&classificacao=PERIGOSO&busca=oleo&incluirInativos=false
    [HttpGet]
    [ProducesResponseType(typeof(List<ResiduoRespostaDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ResiduoRespostaDto>>> Listar([FromQuery] ResiduoFiltroDto filtro)
    {
        var residuos = await _service.ListarAsync(filtro);
        return Ok(residuos.Select(AdicionarUrlPublica));
    }

    // GET /api/residuos/5
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ResiduoRespostaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ResiduoRespostaDto>> Obter(int id)
    {
        var resultado = await _service.ObterAsync(id);
        return resultado.Sucesso ? Ok(AdicionarUrlPublica(resultado.Dados!)) : Falha(resultado);
    }

    // POST /api/residuos
    [HttpPost]
    [ProducesResponseType(typeof(ResiduoRespostaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ResiduoRespostaDto>> Cadastrar(
        [FromForm] ResiduoCriarDto dto,
        CancellationToken cancellationToken)
    {
        try
        {
            var resultado = await _service.CriarAsync(dto, cancellationToken);
            if (!resultado.Sucesso) return Falha(resultado);

            var resposta = AdicionarUrlPublica(resultado.Dados!);
            return CreatedAtAction(nameof(Obter), new { id = resposta.IdResiduo }, resposta);
        }
        catch (ImagemInvalidaException ex)
        {
            return BadRequest(new ProblemDetails { Detail = ex.Message, Status = StatusCodes.Status400BadRequest });
        }
    }

    // PUT /api/residuos/5
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ResiduoRespostaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ResiduoRespostaDto>> Atualizar(
        int id,
        [FromForm] ResiduoAtualizarDto dto,
        CancellationToken cancellationToken)
    {
        try
        {
            var resultado = await _service.AtualizarAsync(id, dto, cancellationToken);
            return resultado.Sucesso ? Ok(AdicionarUrlPublica(resultado.Dados!)) : Falha(resultado);
        }
        catch (ImagemInvalidaException ex)
        {
            return BadRequest(new ProblemDetails { Detail = ex.Message, Status = StatusCodes.Status400BadRequest });
        }
    }

    // PATCH /api/residuos/5/ativo   corpo: { "ativo": true }
    [HttpPatch("{id:int}/ativo")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AlterarAtivo(int id, [FromBody] AlterarAtivoDto dto)
    {
        var resultado = await _service.AlterarAtivoAsync(id, dto.Ativo!.Value);
        return resultado.Sucesso ? NoContent() : Falha(resultado);
    }

    // DELETE /api/residuos/5   (inativa o resíduo: o registro continua no banco)
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Excluir(int id)
    {
        var resultado = await _service.AlterarAtivoAsync(id, false);
        return resultado.Sucesso ? NoContent() : Falha(resultado);
    }

    private ResiduoRespostaDto AdicionarUrlPublica(ResiduoRespostaDto residuo)
    {
        residuo.ImagemUrl = _imagens.UrlPublica(residuo.ImagemUrl);
        return residuo;
    }
}
