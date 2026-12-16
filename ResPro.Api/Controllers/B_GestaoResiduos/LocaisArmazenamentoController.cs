using Microsoft.AspNetCore.Mvc;
using ResPro.Api.Constantes;
using ResPro.Api.DTOs.B_GestaoResiduos;
using ResPro.Api.Services.B_GestaoResiduos;

namespace ResPro.Api.Controllers.B_GestaoResiduos;

// Rota: /api/locais-armazenamento
[ApiController]
[Route(RotasApi.LocaisArmazenamento)]
[Produces("application/json")]
public class LocaisArmazenamentoController : GestaoResiduosControllerBase
{
    private readonly ILocalArmazenamentoService _service;

    public LocaisArmazenamentoController(ILocalArmazenamentoService service)
    {
        _service = service;
    }

    // GET /api/locais-armazenamento?idEmpresa=1&busca=galpao&incluirInativos=false
    [HttpGet]
    [ProducesResponseType(typeof(List<LocalArmazenamentoRespostaDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<LocalArmazenamentoRespostaDto>>> Listar([FromQuery] LocalArmazenamentoFiltroDto filtro)
    {
        return Ok(await _service.ListarAsync(filtro));
    }

    // GET /api/locais-armazenamento/3
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(LocalArmazenamentoRespostaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LocalArmazenamentoRespostaDto>> Obter(int id)
    {
        var resultado = await _service.ObterAsync(id);
        return resultado.Sucesso ? Ok(resultado.Dados) : Falha(resultado);
    }

    // POST /api/locais-armazenamento
    [HttpPost]
    [ProducesResponseType(typeof(LocalArmazenamentoRespostaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<LocalArmazenamentoRespostaDto>> Cadastrar([FromBody] LocalArmazenamentoCriarDto dto)
    {
        var resultado = await _service.CriarAsync(dto);
        if (!resultado.Sucesso) return Falha(resultado);

        return CreatedAtAction(nameof(Obter), new { id = resultado.Dados!.IdLocal }, resultado.Dados);
    }

    // PUT /api/locais-armazenamento/3
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(LocalArmazenamentoRespostaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<LocalArmazenamentoRespostaDto>> Atualizar(int id, [FromBody] LocalArmazenamentoAtualizarDto dto)
    {
        var resultado = await _service.AtualizarAsync(id, dto);
        return resultado.Sucesso ? Ok(resultado.Dados) : Falha(resultado);
    }

    // PATCH /api/locais-armazenamento/3/ativo   corpo: { "ativo": true }
    [HttpPatch("{id:int}/ativo")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AlterarAtivo(int id, [FromBody] AlterarAtivoDto dto)
    {
        var resultado = await _service.AlterarAtivoAsync(id, dto.Ativo!.Value);
        return resultado.Sucesso ? NoContent() : Falha(resultado);
    }

    // DELETE /api/locais-armazenamento/3   (inativa o local: o registro continua no banco)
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
