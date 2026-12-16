
using Microsoft.EntityFrameworkCore;
using ResPro.Api.Constantes;
using ResPro.Api.Data;
using ResPro.Api.DTOs.D_Negociacoes;
using ResPro.Api.Models;

namespace ResPro.Api.Services.D_Negociacoes;

public class DestinacoesService
{
    private readonly ResiControlContext _context;

    public DestinacoesService(ResiControlContext context)
    {
        _context = context;
    }

    // Lista todas as destinações.
    public async Task<ResultadoServico<List<DestinacaoConsultaDto>>> Listar()
    {
        var destinacoes = await _context.Destinacoes
            .AsNoTracking()
            .Include(d => d.EmpresaRemetente)
            .Include(d => d.EmpresaDestinataria)
            .Include(d => d.Negociacoes)
            .ToListAsync();

        var resultado = destinacoes.Select(MapearConsulta).ToList();

        return ResultadoServico<List<DestinacaoConsultaDto>>.Ok(resultado);
    }

    // Busca uma destinação pelo ID.
    public async Task<ResultadoServico<DestinacaoConsultaDto>> BuscarPorId(int id)
    {
        var destinacao = await _context.Destinacoes
            .AsNoTracking()
            .Include(d => d.EmpresaRemetente)
            .Include(d => d.EmpresaDestinataria)
            .Include(d => d.Negociacoes)
            .FirstOrDefaultAsync(d => d.IdDestinacao == id);

        if (destinacao == null)
            return ResultadoServico<DestinacaoConsultaDto>
                .Falha(404, "Destinação não encontrada.");

        return ResultadoServico<DestinacaoConsultaDto>
            .Ok(MapearConsulta(destinacao));
    }

    // Lista as destinações vinculadas a uma negociação.
    public async Task<ResultadoServico<List<DestinacaoConsultaDto>>>
        ListarPorNegociacao(int idNegociacao)
    {
        var negociacaoExiste = await _context.Negociacoes
            .AnyAsync(n => n.IdNegociacao == idNegociacao);

        if (!negociacaoExiste)
            return ResultadoServico<List<DestinacaoConsultaDto>>
                .Falha(404, "Negociação não encontrada.");

        var destinacoes = await _context.Destinacoes
            .AsNoTracking()
            .Where(d => d.Negociacoes.Any(
                n => n.IdNegociacao == idNegociacao))
            .Include(d => d.EmpresaRemetente)
            .Include(d => d.EmpresaDestinataria)
            .Include(d => d.Negociacoes)
            .ToListAsync();

        var resultado = destinacoes.Select(MapearConsulta).ToList();

        return ResultadoServico<List<DestinacaoConsultaDto>>.Ok(resultado);
    }

    // Registra uma nova destinação.
    public async Task<ResultadoServico<object>> Registrar(NovaDestinacaoDto dto)
    {
        if (dto.IdsNegociacoes == null || !dto.IdsNegociacoes.Any())
            return ResultadoServico<object>
                .Falha(400, "Informe ao menos uma negociação.");

        if (dto.IdsNegociacoes.Distinct().Count() != dto.IdsNegociacoes.Count)
            return ResultadoServico<object>
                .Falha(400, "Existem negociações repetidas na solicitação.");

        if (dto.IdEmpresaRemetente == dto.IdEmpresaDestinataria)
            return ResultadoServico<object>
                .Falha(400, "A empresa remetente e destinatária devem ser diferentes.");

        if (dto.TipoDestinacao != TiposDestinacao.Reutilizacao &&
            dto.TipoDestinacao != TiposDestinacao.Reciclagem &&
            dto.TipoDestinacao != TiposDestinacao.Tratamento)
            return ResultadoServico<object>
                .Falha(400, "Tipo de destinação inválido.");

        var empresaRemetente = await _context.Empresas
            .FirstOrDefaultAsync(e => e.IdEmpresa == dto.IdEmpresaRemetente);

        if (empresaRemetente == null)
            return ResultadoServico<object>
                .Falha(404, "Empresa remetente não encontrada.");

        var empresaDestinataria = await _context.Empresas
            .FirstOrDefaultAsync(e => e.IdEmpresa == dto.IdEmpresaDestinataria);

        if (empresaDestinataria == null)
            return ResultadoServico<object>
                .Falha(404, "Empresa destinatária não encontrada.");

        var ids = dto.IdsNegociacoes.Distinct().ToList();

        var negociacoes = await _context.Negociacoes
            .Include(n => n.Anuncio)
                .ThenInclude(a => a.Lote)
                    .ThenInclude(l => l.Residuo)
                        .ThenInclude(r => r.LocalArmazenamento)
                            .ThenInclude(l => l.Empresa)
            .Where(n => ids.Contains(n.IdNegociacao))
            .ToListAsync();

        if (negociacoes.Count != ids.Count)
            return ResultadoServico<object>
                .Falha(404, "Uma ou mais negociações não foram encontradas.");

        foreach (var negociacao in negociacoes)
        {
            if (negociacao.Status != StatusNegociacao.Concluida)
                return ResultadoServico<object>.Falha(
                    400,
                    $"A negociação {negociacao.IdNegociacao} ainda não foi concluída.");

            var idAnunciante = negociacao.Anuncio.Lote.Residuo
                .LocalArmazenamento.Empresa.IdEmpresa;

            if (idAnunciante != dto.IdEmpresaRemetente ||
                negociacao.IdEmpresaSolicitante != dto.IdEmpresaDestinataria)
                return ResultadoServico<object>.Falha(
                    400,
                    "As empresas informadas não correspondem às partes da negociação.");
        }

        var destinacao = new Destinacao
        {
            IdEmpresaRemetente = dto.IdEmpresaRemetente,
            IdEmpresaDestinataria = dto.IdEmpresaDestinataria,
            TipoDestinacao = dto.TipoDestinacao,
            DataDestinacao = DateTime.Now,
            Negociacoes = negociacoes
        };

        _context.Destinacoes.Add(destinacao);
        await _context.SaveChangesAsync();

        return ResultadoServico<object>.Criado(new
        {
            mensagem = "Destinação registrada com sucesso.",
            destinacao.IdDestinacao
        });
    }

    // Converte a entidade para o DTO de consulta.
    private static DestinacaoConsultaDto MapearConsulta(Destinacao destinacao)
    {
        return new DestinacaoConsultaDto
        {
            IdDestinacao = destinacao.IdDestinacao,

            IdEmpresaRemetente = destinacao.IdEmpresaRemetente,
            NomeEmpresaRemetente = destinacao.EmpresaRemetente.RazaoSocial,

            IdEmpresaDestinataria = destinacao.IdEmpresaDestinataria,
            NomeEmpresaDestinataria = destinacao.EmpresaDestinataria.RazaoSocial,

            TipoDestinacao = destinacao.TipoDestinacao,
            DataDestinacao = destinacao.DataDestinacao,

            IdsNegociacoes = destinacao.Negociacoes
                .Select(n => n.IdNegociacao)
                .ToList()
        };
    }
}
