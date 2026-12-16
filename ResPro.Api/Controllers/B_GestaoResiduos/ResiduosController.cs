using Microsoft.AspNetCore.Mvc;
using ResPro.Api.Constantes;
using ResPro.Api.DTOs.B_GestaoResiduos;
using ResPro.Api.Services.B_GestaoResiduos;

namespace ResPro.Api.Controllers.B_GestaoResiduos;

// Rota: /api/residuos
[ApiController]
[Route(RotasApi.Residuos)]
[Produces("application/json")]
public class ResiduosController : GestaoResiduosControllerBase
{
    private readonly IResiduoService _service;

    public ResiduosController(IResiduoService service)
    {
        _service = service;
    }

    // GET /api/residuos?idEmpresa=1&classificacao=PERIGOSO&busca=oleo&incluirInativos=false
    [HttpGet]
    [ProducesResponseType(typeof(List<ResiduoRespostaDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ResiduoRespostaDto>>> Listar([FromQuery] ResiduoFiltroDto filtro)
    {
        return Ok(await _service.ListarAsync(filtro));
    }

    // GET /api/residuos/5
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ResiduoRespostaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ResiduoRespostaDto>> Obter(int id)
    {
        var resultado = await _service.ObterAsync(id);
        return resultado.Sucesso ? Ok(resultado.Dados) : Falha(resultado);
    }

    // POST /api/residuos
    [HttpPost]
    [ProducesResponseType(typeof(ResiduoRespostaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ResiduoRespostaDto>> Cadastrar([FromBody] ResiduoCriarDto dto)
    {
        var resultado = await _service.CriarAsync(dto);
        if (!resultado.Sucesso) return Falha(resultado);

        return CreatedAtAction(nameof(Obter), new { id = resultado.Dados!.IdResiduo }, resultado.Dados);
    }

    // PUT /api/residuos/5
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ResiduoRespostaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ResiduoRespostaDto>> Atualizar(int id, [FromBody] ResiduoAtualizarDto dto)
    {
        var resultado = await _service.AtualizarAsync(id, dto);
        return resultado.Sucesso ? Ok(resultado.Dados) : Falha(resultado);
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
}
