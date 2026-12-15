using Microsoft.AspNetCore.Mvc;
using ResPro.Api.Constantes;
using ResPro.Api.DTOs.B_GestaoResiduos;
using ResPro.Api.Services.B_GestaoResiduos;

namespace ResPro.Api.Controllers.B_GestaoResiduos;

// Rota: /api/lotes
[ApiController]
[Route(RotasApi.Lotes)]
[Produces("application/json")]
public class LotesController : GestaoResiduosControllerBase
{
    private readonly ILoteService _service;

    public LotesController(ILoteService service)
    {
        _service = service;
    }

    // GET /api/lotes?idEmpresa=1&idResiduo=3&statusReaproveitamento=ELEGIVEL&dataInicial=2026-01-01
    [HttpGet]
    [ProducesResponseType(typeof(List<LoteRespostaDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<LoteRespostaDto>>> Listar([FromQuery] LoteFiltroDto filtro)
    {
        return Ok(await _service.ListarAsync(filtro));
    }

    // GET /api/lotes/7
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(LoteRespostaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LoteRespostaDto>> Obter(int id)
    {
        var resultado = await _service.ObterAsync(id);
        return resultado.Sucesso ? Ok(resultado.Dados) : Falha(resultado);
    }

    // POST /api/lotes
    [HttpPost]
    [ProducesResponseType(typeof(LoteRespostaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LoteRespostaDto>> Cadastrar([FromBody] LoteCriarDto dto)
    {
        var resultado = await _service.CriarAsync(dto);
        if (!resultado.Sucesso) return Falha(resultado);

        return CreatedAtAction(nameof(Obter), new { id = resultado.Dados!.IdLote }, resultado.Dados);
    }

    // PUT /api/lotes/7
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(LoteRespostaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<LoteRespostaDto>> Atualizar(int id, [FromBody] LoteAtualizarDto dto)
    {
        var resultado = await _service.AtualizarAsync(id, dto);
        return resultado.Sucesso ? Ok(resultado.Dados) : Falha(resultado);
    }

    // PATCH /api/lotes/7/status   corpo: { "statusReaproveitamento": "ELEGIVEL" }
    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(typeof(LoteRespostaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<LoteRespostaDto>> AlterarStatus(int id, [FromBody] AlterarStatusLoteDto dto)
    {
        var resultado = await _service.AlterarStatusAsync(id, dto.StatusReaproveitamento);
        return resultado.Sucesso ? Ok(resultado.Dados) : Falha(resultado);
    }

    // DELETE /api/lotes/7   (exclui de verdade; só se não houver anúncio nem negociação)
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Excluir(int id)
    {
        var resultado = await _service.ExcluirAsync(id);
        return resultado.Sucesso ? NoContent() : Falha(resultado);
    }
}
