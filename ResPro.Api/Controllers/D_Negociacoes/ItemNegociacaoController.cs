
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using ResPro.Api.Constantes;
using ResPro.Api.Data;
using ResPro.Api.DTOs.D_Negociacoes;

namespace ResPro.Api.Controllers.D_Negociacoes;

[ApiController]
[Route(RotasApi.ItensNegociacao)]
public class ItensNegociacaoController : ControllerBase
{
    private readonly ResiControlContext _context;

    public ItensNegociacaoController(ResiControlContext context)
    {
        _context = context;
    }

    // GET: api/itens-negociacao/negociacao/1
    [HttpGet("negociacao/{idNegociacao:int}")]
    public async Task<ActionResult<IEnumerable<ItemNegociacaoConsultaDto>>>
        ListarPorNegociacao(int idNegociacao)
    {
        var negociacaoExiste = await _context.Negociacoes
            .AnyAsync(n => n.IdNegociacao == idNegociacao);

        if (!negociacaoExiste)
            return NotFound("Negociação não encontrada.");

        var itens = await _context.ItensNegociacao
            .AsNoTracking()
            .Where(i => i.IdNegociacao == idNegociacao)
            .Select(i => new ItemNegociacaoConsultaDto
            {
                IdItem = i.IdItem,
                IdNegociacao = i.IdNegociacao,
                IdLote = i.IdLote,
                NomeResiduo = i.Lote.Residuo.Nome,
                UnidadeMedida = i.Lote.Residuo.UnidadeMedida,
                Quantidade = i.Quantidade
            })
            .ToListAsync();

        return Ok(itens);
    }

    // GET: api/itens-negociacao/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ItemNegociacaoConsultaDto>>
        BuscarPorId(int id)
    {
        var item = await _context.ItensNegociacao
            .AsNoTracking()
            .Where(i => i.IdItem == id)
            .Select(i => new ItemNegociacaoConsultaDto
            {
                IdItem = i.IdItem,
                IdNegociacao = i.IdNegociacao,
                IdLote = i.IdLote,
                NomeResiduo = i.Lote.Residuo.Nome,
                UnidadeMedida = i.Lote.Residuo.UnidadeMedida,
                Quantidade = i.Quantidade
            })
            .FirstOrDefaultAsync();

        if (item == null)
            return NotFound("Item da negociação não encontrado.");

        return Ok(item);
    }
}
