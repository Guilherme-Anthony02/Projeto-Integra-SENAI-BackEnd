
using Microsoft.EntityFrameworkCore;
using ResPro.Api.Data;
using ResPro.Api.DTOs.D_Negociacoes;

namespace ResPro.Api.Services.D_Negociacoes;

public class ItensNegociacaoService
{
    private readonly ResiControlContext _context;

    public ItensNegociacaoService(ResiControlContext context)
    {
        _context = context;
    }

    // Lista os itens de uma negociação.
    public async Task<ResultadoServico<List<ItemNegociacaoConsultaDto>>>
        ListarPorNegociacao(int idNegociacao)
    {
        var negociacaoExiste = await _context.Negociacoes
            .AnyAsync(n => n.IdNegociacao == idNegociacao);

        if (!negociacaoExiste)
            return ResultadoServico<List<ItemNegociacaoConsultaDto>>
                .Falha(404, "Negociação não encontrada.");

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

        return ResultadoServico<List<ItemNegociacaoConsultaDto>>.Ok(itens);
    }

    // Busca um item pelo ID.
    public async Task<ResultadoServico<ItemNegociacaoConsultaDto>>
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
            return ResultadoServico<ItemNegociacaoConsultaDto>
                .Falha(404, "Item da negociação não encontrado.");

        return ResultadoServico<ItemNegociacaoConsultaDto>.Ok(item);
    }
}
