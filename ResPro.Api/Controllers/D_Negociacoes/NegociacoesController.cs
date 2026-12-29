using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using ResPro.Api.Constantes;
using ResPro.Api.Data;
using ResPro.Api.DTOs.D_Negociacoes;
using ResPro.Api.Models;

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
                IdEmpresaAnunciante = n.Anuncio.Lote.Residuo.LocalArmazenamento.Empresa.IdEmpresa,
                NomeEmpresaAnunciante = n.Anuncio.Lote.Residuo.LocalArmazenamento.Empresa.RazaoSocial,
                UnidadeMedida = n.Anuncio.Lote.Residuo.UnidadeMedida,

                QuantidadeSolicitada = n.QuantidadeSolicitada,
                ValorNegociado = n.ValorNegociado,

                FormaPagamento = n.FormaPagamento,
                Status = n.Status,

                DataSolicitacao = n.DataSolicitacao,
                DataConclusao = n.DataConclusao,
                ConfirmacaoAnunciante = n.ConfirmacaoAnunciante,
                ConfirmacaoSolicitante = n.ConfirmacaoSolicitante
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
                IdEmpresaAnunciante = n.Anuncio.Lote.Residuo.LocalArmazenamento.Empresa.IdEmpresa,
                NomeEmpresaAnunciante = n.Anuncio.Lote.Residuo.LocalArmazenamento.Empresa.RazaoSocial,
                UnidadeMedida = n.Anuncio.Lote.Residuo.UnidadeMedida,

                QuantidadeSolicitada = n.QuantidadeSolicitada,
                ValorNegociado = n.ValorNegociado,

                FormaPagamento = n.FormaPagamento,
                Status = n.Status,

                DataSolicitacao = n.DataSolicitacao,
                DataConclusao = n.DataConclusao,
                ConfirmacaoAnunciante = n.ConfirmacaoAnunciante,
                ConfirmacaoSolicitante = n.ConfirmacaoSolicitante
            })
            .FirstOrDefaultAsync();

        if (negociacao == null)
            return NotFound("Negociação não encontrada.");

        return Ok(negociacao);
    }


    // POST: api/negociacoes
    [HttpPost]
    public async Task<IActionResult> Solicitar(NovaNegociacaoDto dto)
    {
        if (dto.QuantidadeSolicitada <= 0)
            return BadRequest("A quantidade solicitada deve ser maior que zero.");

        var anuncio = await _context.Anuncios
            .Include(a => a.Lote)
                .ThenInclude(l => l.Residuo)
                    .ThenInclude(r => r.LocalArmazenamento)
                        .ThenInclude(l => l.Empresa)
            .FirstOrDefaultAsync(a => a.IdAnuncio == dto.IdAnuncio);

        if (anuncio == null)
            return NotFound("Anúncio não encontrado.");

        if (anuncio.Status != "ATIVO")
            return BadRequest("Este anúncio não está ativo.");

        if (anuncio.DataExpiracao.HasValue &&
            anuncio.DataExpiracao.Value < DateOnly.FromDateTime(DateTime.Today))
            return BadRequest("Este anúncio está expirado.");

        var empresaSolicitante = await _context.Empresas
            .FirstOrDefaultAsync(e => e.IdEmpresa == dto.IdEmpresaSolicitante);

        if (empresaSolicitante == null)
            return NotFound("Empresa solicitante não encontrada.");

        if (empresaSolicitante.Situacao != "APROVADA")
            return BadRequest("A empresa precisa estar aprovada para negociar.");

        var empresaAnunciante = anuncio.Lote.Residuo
            .LocalArmazenamento.Empresa;

        if (empresaAnunciante.IdEmpresa == dto.IdEmpresaSolicitante)
            return BadRequest("A empresa não pode negociar o próprio anúncio.");

        if (dto.QuantidadeSolicitada > anuncio.QuantidadeOfertada)
            return BadRequest("A quantidade solicitada ultrapassa a quantidade ofertada.");

        var negociacao = new Negociacao
        {
            IdAnuncio = dto.IdAnuncio,
            IdEmpresaSolicitante = dto.IdEmpresaSolicitante,
            QuantidadeSolicitada = dto.QuantidadeSolicitada,
            ValorNegociado = dto.ValorNegociado,
            FormaPagamento = dto.FormaPagamento,
            Status = StatusNegociacao.Pendente,
            DataSolicitacao = DateTime.Now,

            ItensNegociacao = new List<ItemNegociacao>
    {
        new ItemNegociacao
        {
            IdLote = anuncio.IdLote,
            Quantidade = dto.QuantidadeSolicitada
        }
    }
        };

        _context.Negociacoes.Add(negociacao);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(BuscarPorId),
            new { id = negociacao.IdNegociacao },
            new { mensagem = "Solicitação enviada com sucesso.", id = negociacao.IdNegociacao }
        );
    }


    [HttpPatch("{id}/aceitar")]
    public async Task<IActionResult> Aceitar(
        int id,
        [FromBody] RespostaNegociacaoDto dto)
    {
        return await ResponderNegociacao(id, dto, "ACEITA");
    }

    [HttpPatch("{id}/recusar")]
    public async Task<IActionResult> Recusar(
        int id,
        [FromBody] RespostaNegociacaoDto dto)
    {
        return await ResponderNegociacao(id, dto, "RECUSADA");
    }


    private async Task<IActionResult> ResponderNegociacao(
        int id,
        RespostaNegociacaoDto dto,
        string novoStatus)
    {
        var negociacao = await _context.Negociacoes
            .Include(n => n.Anuncio)
                .ThenInclude(a => a.Lote)
                    .ThenInclude(l => l.Residuo)
                        .ThenInclude(r => r.LocalArmazenamento)
                            .ThenInclude(l => l.Empresa)
            .FirstOrDefaultAsync(n => n.IdNegociacao == id);

        if (negociacao == null)
            return NotFound("Negociação não encontrada.");

        if (negociacao.Status != StatusNegociacao.Pendente)
            return BadRequest("Esta negociação já recebeu uma resposta.");

        var idEmpresaAnunciante =
            negociacao.Anuncio.Lote.Residuo
                .LocalArmazenamento.Empresa.IdEmpresa;

        if (dto.IdEmpresaResponsavel != idEmpresaAnunciante)
            return Forbid();

        negociacao.Status = novoStatus;

        await _context.SaveChangesAsync();

        return Ok(new
        {
            mensagem = novoStatus == StatusNegociacao.Aceita
                ? "Negociação aceita com sucesso."
                : "Negociação recusada com sucesso.",
            negociacao.IdNegociacao,
            negociacao.Status
        });
    }

    // PATCH: api/negociacoes/{id}/cancelar
    [HttpPatch("{id:int}/cancelar")]
    public async Task<IActionResult> Cancelar(
        int id,
        [FromBody] RespostaNegociacaoDto dto)
    {
        var negociacao = await _context.Negociacoes
            .Include(n => n.Anuncio)
                .ThenInclude(a => a.Lote)
                    .ThenInclude(l => l.Residuo)
                        .ThenInclude(r => r.LocalArmazenamento)
                            .ThenInclude(l => l.Empresa)
            .FirstOrDefaultAsync(n => n.IdNegociacao == id);

        if (negociacao == null)
            return NotFound("Negociação não encontrada.");

        if (negociacao.Status != StatusNegociacao.Pendente &&
            negociacao.Status != StatusNegociacao.Aceita)
            return BadRequest("Esta negociação não pode ser cancelada.");

        var idEmpresaAnunciante = negociacao.Anuncio.Lote.Residuo
            .LocalArmazenamento.Empresa.IdEmpresa;

        var empresaSolicitante = negociacao.IdEmpresaSolicitante;

        if (dto.IdEmpresaResponsavel != idEmpresaAnunciante &&
            dto.IdEmpresaResponsavel != empresaSolicitante)
            return Forbid();

        negociacao.Status = StatusNegociacao.Cancelada;

        await _context.SaveChangesAsync();

        return Ok(new
        {
            mensagem = "Negociação cancelada com sucesso.",
            negociacao.IdNegociacao,
            negociacao.Status
        });
    }

    // PATCH: api/negociacoes/{id}/concluir
    [HttpPatch("{id:int}/concluir")]
    public async Task<IActionResult> Concluir(
        int id,
        [FromBody] RespostaNegociacaoDto dto)
    {
        var negociacao = await _context.Negociacoes
            .Include(n => n.Anuncio)
                .ThenInclude(a => a.Lote)
                    .ThenInclude(l => l.Residuo)
                        .ThenInclude(r => r.LocalArmazenamento)
                            .ThenInclude(l => l.Empresa)
            .FirstOrDefaultAsync(n => n.IdNegociacao == id);

        if (negociacao == null)
            return NotFound("Negociação não encontrada.");

        if (negociacao.Status != StatusNegociacao.Aceita)
            return BadRequest("Somente negociações aceitas podem ser concluídas.");

        var idEmpresaAnunciante = negociacao.Anuncio.Lote.Residuo
            .LocalArmazenamento.Empresa.IdEmpresa;

        // A empresa vem do login, para uma não confirmar em nome da outra.
        if (User.FindFirst("idEmpresa")?.Value != dto.IdEmpresaResponsavel.ToString())
            return Forbid();

        if (dto.IdEmpresaResponsavel == idEmpresaAnunciante)
            negociacao.ConfirmacaoAnunciante = true;
        else if (dto.IdEmpresaResponsavel == negociacao.IdEmpresaSolicitante)
            negociacao.ConfirmacaoSolicitante = true;
        else
            return Forbid();

        if (negociacao.ConfirmacaoAnunciante && negociacao.ConfirmacaoSolicitante)
        {
            negociacao.Status = StatusNegociacao.Concluida;
            negociacao.DataConclusao = DateTime.Now;
        }

        await _context.SaveChangesAsync();

        return Ok(new
        {
            mensagem = negociacao.Status == StatusNegociacao.Concluida
                ? "Negociação concluída com sucesso."
                : "Confirmação registrada. Aguardando a outra empresa.",
            negociacao.IdNegociacao,
            negociacao.Status,
            negociacao.DataConclusao
        });
    }

    [HttpPatch("{id:int}/pagamento")]
    public async Task<IActionResult> AtualizarPagamento(
        int id,
        [FromBody] AtualizarPagamentoNegociacaoDto dto)
    {
        var negociacao = await _context.Negociacoes
            .Include(n => n.Anuncio)
                .ThenInclude(a => a.Lote)
                    .ThenInclude(l => l.Residuo)
                        .ThenInclude(r => r.LocalArmazenamento)
                            .ThenInclude(l => l.Empresa)
            .FirstOrDefaultAsync(n => n.IdNegociacao == id);

        if (negociacao == null)
            return NotFound("Negociação não encontrada.");

        if (negociacao.Status != StatusNegociacao.Pendente &&
            negociacao.Status != StatusNegociacao.Aceita)
            return BadRequest("O pagamento só pode ser alterado enquanto a negociação estiver pendente ou aceita.");

        var idEmpresaAnunciante = negociacao.Anuncio.Lote.Residuo
            .LocalArmazenamento.Empresa.IdEmpresa;
        if (dto.IdEmpresaResponsavel != idEmpresaAnunciante &&
            dto.IdEmpresaResponsavel != negociacao.IdEmpresaSolicitante)
            return Forbid();

        if (dto.ValorNegociado is < 0 or > 99999999.99m)
            return BadRequest("O valor negociado deve estar entre zero e 99.999.999,99.");

        var formasPermitidas = new[] { "PIX", "BOLETO", "CRÉDITO", "DÉBITO" };
        if (dto.FormaPagamento is not null &&
            !formasPermitidas.Contains(dto.FormaPagamento))
            return BadRequest("Forma de pagamento inválida.");

        // Se os termos mudarem, as duas empresas precisam confirmar de novo.
        if (negociacao.ValorNegociado != dto.ValorNegociado ||
            negociacao.FormaPagamento != dto.FormaPagamento)
        {
            negociacao.ConfirmacaoAnunciante = false;
            negociacao.ConfirmacaoSolicitante = false;
        }

        negociacao.ValorNegociado = dto.ValorNegociado;
        negociacao.FormaPagamento = dto.FormaPagamento;
        await _context.SaveChangesAsync();

        return NoContent();
    }
}