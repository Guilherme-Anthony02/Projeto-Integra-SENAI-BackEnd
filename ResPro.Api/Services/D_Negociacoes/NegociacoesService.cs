
using Microsoft.EntityFrameworkCore;
using ResPro.Api.Constantes;
using ResPro.Api.Data;
using ResPro.Api.DTOs.D_Negociacoes;
using ResPro.Api.Models;

namespace ResPro.Api.Services.D_Negociacoes;

public class NegociacoesService
{
    private readonly ResiControlContext _context;

    public NegociacoesService(ResiControlContext context)
    {
        _context = context;
    }

    // Lista todas as negociações.
    public async Task<ResultadoServico<List<NegociacaoConsultaDto>>> Listar()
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

        return ResultadoServico<List<NegociacaoConsultaDto>>.Ok(negociacoes);
    }

    // Busca uma negociação pelo ID.
    public async Task<ResultadoServico<NegociacaoConsultaDto>> BuscarPorId(int id)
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
            return ResultadoServico<NegociacaoConsultaDto>
                .Falha(404, "Negociação não encontrada.");

        return ResultadoServico<NegociacaoConsultaDto>.Ok(negociacao);
    }

    // Registra uma nova solicitação de negociação.
    public async Task<ResultadoServico<object>> Solicitar(NovaNegociacaoDto dto)
    {
        if (dto.QuantidadeSolicitada <= 0)
            return ResultadoServico<object>.Falha(
                400, "A quantidade solicitada deve ser maior que zero.");

        var anuncio = await _context.Anuncios
            .Include(a => a.Lote)
                .ThenInclude(l => l.Residuo)
                    .ThenInclude(r => r.LocalArmazenamento)
                        .ThenInclude(l => l.Empresa)
            .FirstOrDefaultAsync(a => a.IdAnuncio == dto.IdAnuncio);

        if (anuncio == null)
            return ResultadoServico<object>.Falha(404, "Anúncio não encontrado.");

        if (anuncio.Status != "ATIVO")
            return ResultadoServico<object>.Falha(400, "Este anúncio não está ativo.");

        if (anuncio.DataExpiracao.HasValue &&
            anuncio.DataExpiracao.Value < DateOnly.FromDateTime(DateTime.Today))
            return ResultadoServico<object>.Falha(400, "Este anúncio está expirado.");

        var empresaSolicitante = await _context.Empresas
            .FirstOrDefaultAsync(e => e.IdEmpresa == dto.IdEmpresaSolicitante);

        if (empresaSolicitante == null)
            return ResultadoServico<object>.Falha(
                404, "Empresa solicitante não encontrada.");

        if (empresaSolicitante.Situacao != "APROVADA")
            return ResultadoServico<object>.Falha(
                400, "A empresa precisa estar aprovada para negociar.");

        var empresaAnunciante = anuncio.Lote.Residuo
            .LocalArmazenamento.Empresa;

        if (empresaAnunciante.IdEmpresa == dto.IdEmpresaSolicitante)
            return ResultadoServico<object>.Falha(
                400, "A empresa não pode negociar o próprio anúncio.");

        if (dto.QuantidadeSolicitada > anuncio.QuantidadeOfertada)
            return ResultadoServico<object>.Falha(
                400, "A quantidade solicitada ultrapassa a quantidade ofertada.");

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

        var resposta = new
        {
            mensagem = "Solicitação enviada com sucesso.",
            id = negociacao.IdNegociacao
        };

        return ResultadoServico<object>.Criado(resposta);
    }

    // Aceita uma negociação.
    public Task<ResultadoServico<object>> Aceitar(
        int id, RespostaNegociacaoDto dto)
    {
        return Responder(id, dto, StatusNegociacao.Aceita);
    }

    // Recusa uma negociação.
    public Task<ResultadoServico<object>> Recusar(
        int id, RespostaNegociacaoDto dto)
    {
        return Responder(id, dto, StatusNegociacao.Recusada);
    }

    // Aplica a resposta do anunciante.
    private async Task<ResultadoServico<object>> Responder(
        int id,
        RespostaNegociacaoDto dto,
        string novoStatus)
    {
        var negociacao = await BuscarComAnunciante(id);

        if (negociacao == null)
            return ResultadoServico<object>.Falha(
                404, "Negociação não encontrada.");

        if (negociacao.Status != StatusNegociacao.Pendente)
            return ResultadoServico<object>.Falha(
                400, "Esta negociação já recebeu uma resposta.");

        var idEmpresaAnunciante = ObterIdEmpresaAnunciante(negociacao);

        if (dto.IdEmpresaResponsavel != idEmpresaAnunciante)
            return ResultadoServico<object>.Falha(403, "Acesso não autorizado.");

        negociacao.Status = novoStatus;

        await _context.SaveChangesAsync();

        return ResultadoServico<object>.Ok(new
        {
            mensagem = novoStatus == StatusNegociacao.Aceita
                ? "Negociação aceita com sucesso."
                : "Negociação recusada com sucesso.",
            negociacao.IdNegociacao,
            negociacao.Status
        });
    }

    // Cancela uma negociação pendente ou aceita.
    public async Task<ResultadoServico<object>> Cancelar(
        int id, RespostaNegociacaoDto dto)
    {
        var negociacao = await BuscarComAnunciante(id);

        if (negociacao == null)
            return ResultadoServico<object>.Falha(
                404, "Negociação não encontrada.");

        if (negociacao.Status != StatusNegociacao.Pendente &&
            negociacao.Status != StatusNegociacao.Aceita)
            return ResultadoServico<object>.Falha(
                400, "Esta negociação não pode ser cancelada.");

        var idEmpresaAnunciante = ObterIdEmpresaAnunciante(negociacao);
        var idEmpresaSolicitante = negociacao.IdEmpresaSolicitante;

        if (dto.IdEmpresaResponsavel != idEmpresaAnunciante &&
            dto.IdEmpresaResponsavel != idEmpresaSolicitante)
            return ResultadoServico<object>.Falha(403, "Acesso não autorizado.");

        negociacao.Status = StatusNegociacao.Cancelada;

        await _context.SaveChangesAsync();

        return ResultadoServico<object>.Ok(new
        {
            mensagem = "Negociação cancelada com sucesso.",
            negociacao.IdNegociacao,
            negociacao.Status
        });
    }

    // Conclui uma negociação aceita.
    public async Task<ResultadoServico<object>> Concluir(
        int id, RespostaNegociacaoDto dto)
    {
        var negociacao = await BuscarComAnunciante(id);

        if (negociacao == null)
            return ResultadoServico<object>.Falha(
                404, "Negociação não encontrada.");

        if (negociacao.Status != StatusNegociacao.Aceita)
            return ResultadoServico<object>.Falha(
                400, "Somente negociações aceitas podem ser concluídas.");

        var idEmpresaAnunciante = ObterIdEmpresaAnunciante(negociacao);

        if (dto.IdEmpresaResponsavel != idEmpresaAnunciante)
            return ResultadoServico<object>.Falha(403, "Acesso não autorizado.");

        negociacao.Status = StatusNegociacao.Concluida;
        negociacao.DataConclusao = DateTime.Now;

        await _context.SaveChangesAsync();

        return ResultadoServico<object>.Ok(new
        {
            mensagem = "Negociação concluída com sucesso.",
            negociacao.IdNegociacao,
            negociacao.Status,
            negociacao.DataConclusao
        });
    }

    // Carrega a negociação e os dados da empresa anunciante.
    private async Task<Negociacao?> BuscarComAnunciante(int id)
    {
        return await _context.Negociacoes
            .Include(n => n.Anuncio)
                .ThenInclude(a => a.Lote)
                    .ThenInclude(l => l.Residuo)
                        .ThenInclude(r => r.LocalArmazenamento)
                            .ThenInclude(l => l.Empresa)
            .FirstOrDefaultAsync(n => n.IdNegociacao == id);
    }

    private static int ObterIdEmpresaAnunciante(Negociacao negociacao)
    {
        return negociacao.Anuncio.Lote.Residuo
            .LocalArmazenamento.Empresa.IdEmpresa;
    }
}
