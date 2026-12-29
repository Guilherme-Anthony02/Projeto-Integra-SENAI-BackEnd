using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ResPro.Api.Constantes;
using ResPro.Api.DTOs.C_Marketplace;
using ResPro.Api.Services.C_Marketplace;
using ResPro.Api.Services.Imagens;

namespace ResPro.Api.Controllers.C_Marketplace;

[ApiController]
[Route(RotasApi.Anuncios)]
public sealed class AnunciosController(IAnuncioService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar(CancellationToken ct) => await Executar(() => service.ListarAsync(ct));

    [HttpGet("meus")]
    [Authorize]
    public async Task<IActionResult> Meus(CancellationToken ct) => await Executar(() => service.MeusAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Buscar(int id, CancellationToken ct) => await Executar(() => service.BuscarAsync(id, ct));

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Publicar(NovoAnuncioDto dto, CancellationToken ct)
    {
        try { var criado = await service.PublicarAsync(dto, ct); return CreatedAtAction(nameof(Buscar), new { id = criado.IdAnuncio }, criado); }
        catch (MarketplaceRegraDeNegocioException ex) { return Problem(detail: ex.Message, statusCode: 400); }
        catch (MarketplaceAcessoNegadoException ex) { return Problem(detail: ex.Message, statusCode: 403); }
        catch (MarketplaceNaoEncontradoException ex) { return Problem(detail: ex.Message, statusCode: 404); }
    }

    [HttpPost("{id:int}/foto")]
    [Authorize]
    public async Task<IActionResult> AdicionarFoto(int id, IFormFile foto, CancellationToken ct)
    {
        try { await service.AdicionarFotoAsync(id, foto, ct); return NoContent(); }
        catch (ImagemInvalidaException ex) { return Problem(detail: ex.Message, statusCode: 400); }
        catch (MarketplaceAcessoNegadoException ex) { return Problem(detail: ex.Message, statusCode: 403); }
        catch (MarketplaceNaoEncontradoException ex) { return Problem(detail: ex.Message, statusCode: 404); }
    }

    [HttpPatch("{id:int}/status")]
    [Authorize]
    public async Task<IActionResult> AlterarStatus(int id, AlterarStatusDto dto, CancellationToken ct)
    {
        try { await service.AlterarStatusAsync(id, dto.Status, ct); return NoContent(); }
        catch (MarketplaceRegraDeNegocioException ex) { return Problem(detail: ex.Message, statusCode: 400); }
        catch (MarketplaceAcessoNegadoException ex) { return Problem(detail: ex.Message, statusCode: 403); }
        catch (MarketplaceNaoEncontradoException ex) { return Problem(detail: ex.Message, statusCode: 404); }
    }

    private async Task<IActionResult> Executar<T>(Func<Task<T>> acao)
    {
        try { return Ok(await acao()); }
        catch (MarketplaceRegraDeNegocioException ex) { return Problem(detail: ex.Message, statusCode: 400); }
        catch (MarketplaceAcessoNegadoException ex) { return Problem(detail: ex.Message, statusCode: 403); }
        catch (MarketplaceNaoEncontradoException ex) { return Problem(detail: ex.Message, statusCode: 404); }
    }
}