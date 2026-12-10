
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using ResPro.Api.Constantes;
using ResPro.Api.Data;
using ResPro.Api.DTOs.D_Negociacoes;

namespace ResPro.Api.Controllers.D_Negociacoes;

[ApiController]
[Route(RotasApi.Negociacoes)]
public class NegociacoesController : ControllerBase
{
    private readonly ResiControlContext _context;

    public NegociacoesController(ResiControlContext context)
    {
        _context = context;
    }

    // GET: api/negociacoes
    [HttpGet]
    public async Task<ActionResult<IEnumerable<NegociacaoConsultaDto>>> Listar()
    {
        var negociacoes = await _context.Negociacoes
            .AsNoTracking()
            .Select(n => new NegociacaoConsultaDto
            {
                IdNegociacao = n.IdNegociacao,
                IdAnuncio = n.IdAnuncio,
                TituloAnuncio = n.Anuncio.Titulo,

                IdEmpresaSolicitante = n.IdEmpresaSolicitante,
                NomeEmpresaSolicitante = n.EmpresaSolicitante.RazaoSocial,

                QuantidadeSolicitada = n.QuantidadeSolicitada,
                ValorNegociado = n.ValorNegociado,

                FormaPagamento = n.FormaPagamento,
                Status = n.Status,

                DataSolicitacao = n.DataSolicitacao,
                DataConclusao = n.DataConclusao
            })
            .ToListAsync();

        return Ok(negociacoes);
    }

    // GET: api/negociacoes/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<NegociacaoConsultaDto>> BuscarPorId(int id)
    {
        var negociacao = await _context.Negociacoes
            .AsNoTracking()
            .Where(n => n.IdNegociacao == id)
            .Select(n => new NegociacaoConsultaDto
            {
                IdNegociacao = n.IdNegociacao,
                IdAnuncio = n.IdAnuncio,
                TituloAnuncio = n.Anuncio.Titulo,

                IdEmpresaSolicitante = n.IdEmpresaSolicitante,
                NomeEmpresaSolicitante = n.EmpresaSolicitante.RazaoSocial,

                QuantidadeSolicitada = n.QuantidadeSolicitada,
                ValorNegociado = n.ValorNegociado,

                FormaPagamento = n.FormaPagamento,
                Status = n.Status,

                DataSolicitacao = n.DataSolicitacao,
                DataConclusao = n.DataConclusao
            })
            .FirstOrDefaultAsync();

        if (negociacao == null)
            return NotFound("Negociação não encontrada.");

        return Ok(negociacao);
    }
}
