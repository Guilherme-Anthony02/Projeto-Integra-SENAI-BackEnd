using Microsoft.AspNetCore.Mvc;

using Microsoft.EntityFrameworkCore;

using ResPro.Api.Constantes;
using ResPro.Api.Data;
using ResPro.Api.DTOs.D_Negociacoes;
using ResPro.Api.Models;

namespace ResPro.Api.Controllers.D_Negociacoes;

[ApiController]
[Route(RotasApi.Destinacoes)]
public class DestinacoesController : ControllerBase
{
    private readonly ResiControlContext _context;

    public DestinacoesController(ResiControlContext context)
    {
        _context = context;
    }

    // GET: api/destinacoes
    [HttpGet]
    public async Task<ActionResult<IEnumerable<DestinacaoConsultaDto>>> Listar()
    {
        var destinacoes = await _context.Destinacoes
            .AsNoTracking()
            .Include(d => d.EmpresaRemetente)
            .Include(d => d.EmpresaDestinataria)
            .Include(d => d.Negociacoes)
            .ToListAsync();

        return Ok(destinacoes.Select(MapearConsulta));
    }

    // GET: api/destinacoes/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<DestinacaoConsultaDto>> BuscarPorId(int id)
    {
        var destinacao = await _context.Destinacoes
            .AsNoTracking()
            .Include(d => d.EmpresaRemetente)
            .Include(d => d.EmpresaDestinataria)
            .Include(d => d.Negociacoes)
            .FirstOrDefaultAsync(d => d.IdDestinacao == id);

        if (destinacao == null)
            return NotFound("Destinação não encontrada.");

        return Ok(MapearConsulta(destinacao));
    }

    // GET: api/destinacoes/negociacao/1
    [HttpGet("negociacao/{idNegociacao:int}")]
    public async Task<ActionResult<IEnumerable<DestinacaoConsultaDto>>>
        ListarPorNegociacao(int idNegociacao)
    {
        var destinacoes = await _context.Destinacoes
            .AsNoTracking()
            .Where(d => d.Negociacoes.Any(
                n => n.IdNegociacao == idNegociacao))
            .Include(d => d.EmpresaRemetente)
            .Include(d => d.EmpresaDestinataria)
            .Include(d => d.Negociacoes)
            .ToListAsync();

        return Ok(destinacoes.Select(MapearConsulta));
    }

    // POST: api/destinacoes
    [HttpPost]
    public async Task<IActionResult> Registrar(NovaDestinacaoDto dto)
    {
        if (dto.IdsNegociacoes == null || !dto.IdsNegociacoes.Any())
            return BadRequest("Informe ao menos uma negociação.");

        if (dto.IdsNegociacoes.Distinct().Count() != dto.IdsNegociacoes.Count)
            return BadRequest("Existem negociações repetidas na solicitação.");

        if (dto.IdEmpresaRemetente == dto.IdEmpresaDestinataria)
            return BadRequest("A empresa remetente e destinatária devem ser diferentes.");

        if (dto.TipoDestinacao != TiposDestinacao.Reutilizacao &&
            dto.TipoDestinacao != TiposDestinacao.Reciclagem &&
            dto.TipoDestinacao != TiposDestinacao.Tratamento)
            return BadRequest("Tipo de destinação inválido.");

        var empresaRemetente = await _context.Empresas
            .FirstOrDefaultAsync(e => e.IdEmpresa == dto.IdEmpresaRemetente);

        if (empresaRemetente == null)
            return NotFound("Empresa remetente não encontrada.");

        var empresaDestinataria = await _context.Empresas
            .FirstOrDefaultAsync(e => e.IdEmpresa == dto.IdEmpresaDestinataria);

        if (empresaDestinataria == null)
            return NotFound("Empresa destinatária não encontrada.");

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
            return NotFound("Uma ou mais negociações não foram encontradas.");

        foreach (var negociacao in negociacoes)
        {
            if (negociacao.Status != StatusNegociacao.Concluida)
                return BadRequest(
                    $"A negociação {negociacao.IdNegociacao} ainda não foi concluída.");

            var idAnunciante = negociacao.Anuncio.Lote.Residuo
                .LocalArmazenamento.Empresa.IdEmpresa;

            if (idAnunciante != dto.IdEmpresaRemetente ||
                negociacao.IdEmpresaSolicitante != dto.IdEmpresaDestinataria)
                return BadRequest(
                    "As empresas informadas não correspondem às partes da negociação.");
        }

        var destinacao = new Destinacao
        {
            IdEmpresaRemetente = dto.IdEmpresaRemetente,
            IdEmpresaDestinataria = dto.IdEmpresaDestinataria,
            TipoDestinacao = dto.TipoDestinacao,
            DataDestinacao = dto.DataDestinacao ?? DateTime.Now,
            Negociacoes = negociacoes
        };

        _context.Destinacoes.Add(destinacao);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(BuscarPorId),
            new { id = destinacao.IdDestinacao },
            new
            {
                mensagem = "Destinação registrada com sucesso.",
                destinacao.IdDestinacao
            }
        );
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