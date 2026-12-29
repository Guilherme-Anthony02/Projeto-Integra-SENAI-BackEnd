using Microsoft.EntityFrameworkCore;
using ResPro.Api.Constantes;
using ResPro.Api.Data;
using ResPro.Api.DTOs.B_GestaoResiduos;
using ResPro.Api.Models;

namespace ResPro.Api.Services.B_GestaoResiduos;

public interface ILoteService
{
    Task<List<LoteRespostaDto>> ListarAsync(LoteFiltroDto filtro);
    Task<ResultadoServico<LoteRespostaDto>> ObterAsync(int id);
    Task<ResultadoServico<LoteRespostaDto>> CriarAsync(LoteCriarDto dto);
    Task<ResultadoServico<LoteRespostaDto>> AtualizarAsync(int id, LoteAtualizarDto dto);
    Task<ResultadoServico<LoteRespostaDto>> AlterarStatusAsync(int id, string statusReaproveitamento);
    Task<ResultadoServico> ExcluirAsync(int id);
}

// Regras de negócio dos lotes (cada lote pertence a um resíduo).
public class LoteService : ILoteService
{
    private const decimal QuantidadeMaxima = 99999999.99m; // DECIMAL(10,2)

    private readonly ResiControlContext _context;

    public LoteService(ResiControlContext context)
    {
        _context = context;
    }

    // ===== Consultas =====

    public async Task<List<LoteRespostaDto>> ListarAsync(LoteFiltroDto filtro)
    {
        var consulta = _context.LotesResiduos.AsNoTracking().AsQueryable();

        if (!filtro.IncluirResiduosInativos)
            consulta = consulta.Where(l => l.Residuo.Ativo == true);

        if (filtro.IdEmpresa.HasValue)
        {
            var idEmpresa = filtro.IdEmpresa.Value;
            consulta = consulta.Where(l => l.Residuo.Usuario.IdEmpresa == idEmpresa);
        }

        if (filtro.IdResiduo.HasValue)
        {
            var idResiduo = filtro.IdResiduo.Value;
            consulta = consulta.Where(l => l.IdResiduo == idResiduo);
        }

        if (!string.IsNullOrWhiteSpace(filtro.StatusReaproveitamento))
        {
            var status = filtro.StatusReaproveitamento.Trim();
            consulta = consulta.Where(l => l.StatusReaproveitamento == status);
        }

        if (filtro.DataInicial.HasValue)
        {
            var inicio = filtro.DataInicial.Value;
            consulta = consulta.Where(l => l.DataGeracao >= inicio);
        }

        if (filtro.DataFinal.HasValue)
        {
            var fim = filtro.DataFinal.Value;
            consulta = consulta.Where(l => l.DataGeracao <= fim);
        }

        return await Projetar(consulta)
            .OrderByDescending(l => l.DataGeracao)
            .ThenByDescending(l => l.IdLote)
            .ToListAsync();
    }

    public async Task<ResultadoServico<LoteRespostaDto>> ObterAsync(int id)
    {
        var dto = await Projetar(_context.LotesResiduos.AsNoTracking().Where(l => l.IdLote == id))
            .FirstOrDefaultAsync();

        return dto is null
            ? ResultadoServico<LoteRespostaDto>.Falha(TipoErro.NaoEncontrado, "Lote não encontrado.")
            : ResultadoServico<LoteRespostaDto>.Ok(dto);
    }

    // ===== Cadastro =====

    public async Task<ResultadoServico<LoteRespostaDto>> CriarAsync(LoteCriarDto dto)
    {
        var residuo = await _context.Residuos.AsNoTracking()
            .FirstOrDefaultAsync(r => r.IdResiduo == dto.IdResiduo);
        if (residuo is null)
            return ResultadoServico<LoteRespostaDto>.Falha(TipoErro.NaoEncontrado, "Resíduo não encontrado.");
        if (residuo.Ativo != true)
            return ResultadoServico<LoteRespostaDto>.Falha(TipoErro.Validacao, "Não é possível formar lote de um resíduo inativo.");

        var erroQuantidade = ValidarQuantidade(dto.QuantidadeInicial, residuo.UnidadeMedida);
        if (erroQuantidade is not null)
            return ResultadoServico<LoteRespostaDto>.Falha(TipoErro.Validacao, erroQuantidade);

        var status = string.IsNullOrWhiteSpace(dto.StatusReaproveitamento)
            ? StatusReaproveitamento.Pendente
            : dto.StatusReaproveitamento.Trim();
        if (!ValoresPermitidos.StatusValido(status))
            return ResultadoServico<LoteRespostaDto>.Falha(TipoErro.Validacao, MensagemStatusInvalido());

        var data = dto.DataGeracao ?? DateOnly.FromDateTime(DateTime.Today);
        var erroData = ValidarData(data);
        if (erroData is not null)
            return ResultadoServico<LoteRespostaDto>.Falha(TipoErro.Validacao, erroData);

        var lote = new LoteResiduo
        {
            IdResiduo = dto.IdResiduo,
            QuantidadeInicial = dto.QuantidadeInicial,
            DataGeracao = data,
            StatusReaproveitamento = status
        };

        _context.LotesResiduos.Add(lote);
        await _context.SaveChangesAsync();

        return await ObterAsync(lote.IdLote);
    }

    // ===== Atualização =====

    public async Task<ResultadoServico<LoteRespostaDto>> AtualizarAsync(int id, LoteAtualizarDto dto)
    {
        var lote = await _context.LotesResiduos
            .Include(l => l.Residuo)
            .FirstOrDefaultAsync(l => l.IdLote == id);
        if (lote is null)
            return ResultadoServico<LoteRespostaDto>.Falha(TipoErro.NaoEncontrado, "Lote não encontrado.");

        var erroQuantidade = ValidarQuantidade(dto.QuantidadeInicial, lote.Residuo.UnidadeMedida);
        if (erroQuantidade is not null)
            return ResultadoServico<LoteRespostaDto>.Falha(TipoErro.Validacao, erroQuantidade);

        var status = dto.StatusReaproveitamento.Trim();
        if (!ValoresPermitidos.StatusValido(status))
            return ResultadoServico<LoteRespostaDto>.Falha(TipoErro.Validacao, MensagemStatusInvalido());

        var data = dto.DataGeracao!.Value;
        var erroData = ValidarData(data);
        if (erroData is not null)
            return ResultadoServico<LoteRespostaDto>.Falha(TipoErro.Validacao, erroData);

        // Lote já usado em negociação não pode mudar de quantidade; anúncio não pode passar da quantidade do lote.
        if (dto.QuantidadeInicial != lote.QuantidadeInicial)
        {
            if (await _context.ItensNegociacao.AnyAsync(i => i.IdLote == id))
            {
                return ResultadoServico<LoteRespostaDto>.Falha(
                    TipoErro.Conflito, "O lote já foi usado em negociação e não pode mudar de quantidade.");
            }

            var novaQuantidade = dto.QuantidadeInicial;
            if (await _context.Anuncios.AnyAsync(a => a.IdLote == id && a.QuantidadeOfertada > novaQuantidade))
            {
                return ResultadoServico<LoteRespostaDto>.Falha(
                    TipoErro.Validacao, "Existe anúncio com quantidade ofertada maior que a nova quantidade do lote.");
            }
        }

        var erroStatus = await VerificarStatusComAnuncioAtivoAsync(id, status);
        if (erroStatus is not null)
            return ResultadoServico<LoteRespostaDto>.Falha(TipoErro.Conflito, erroStatus);

        lote.QuantidadeInicial = dto.QuantidadeInicial;
        lote.DataGeracao = data;
        lote.StatusReaproveitamento = status;

        await _context.SaveChangesAsync();

        return await ObterAsync(id);
    }

    public async Task<ResultadoServico<LoteRespostaDto>> AlterarStatusAsync(int id, string statusReaproveitamento)
    {
        var lote = await _context.LotesResiduos.FirstOrDefaultAsync(l => l.IdLote == id);
        if (lote is null)
            return ResultadoServico<LoteRespostaDto>.Falha(TipoErro.NaoEncontrado, "Lote não encontrado.");

        var status = (statusReaproveitamento ?? string.Empty).Trim();
        if (!ValoresPermitidos.StatusValido(status))
            return ResultadoServico<LoteRespostaDto>.Falha(TipoErro.Validacao, MensagemStatusInvalido());

        var erroStatus = await VerificarStatusComAnuncioAtivoAsync(id, status);
        if (erroStatus is not null)
            return ResultadoServico<LoteRespostaDto>.Falha(TipoErro.Conflito, erroStatus);

        lote.StatusReaproveitamento = status;
        await _context.SaveChangesAsync();

        return await ObterAsync(id);
    }

    // ===== Exclusão =====

    public async Task<ResultadoServico> ExcluirAsync(int id)
    {
        var lote = await _context.LotesResiduos.FirstOrDefaultAsync(l => l.IdLote == id);
        if (lote is null)
            return ResultadoServico.Falha(TipoErro.NaoEncontrado, "Lote não encontrado.");

        var usado = await _context.Anuncios.AnyAsync(a => a.IdLote == id)
                    || await _context.ItensNegociacao.AnyAsync(i => i.IdLote == id);
        if (usado)
        {
            return ResultadoServico.Falha(
                TipoErro.Conflito, "O lote possui anúncios ou negociações e não pode ser excluído.");
        }

        _context.LotesResiduos.Remove(lote);
        await _context.SaveChangesAsync();

        return ResultadoServico.Ok();
    }

    // ===== Apoio =====

    private static IQueryable<LoteRespostaDto> Projetar(IQueryable<LoteResiduo> consulta) =>
        consulta.Select(l => new LoteRespostaDto
        {
            IdLote = l.IdLote,
            IdResiduo = l.IdResiduo,
            NomeResiduo = l.Residuo.Nome,
            Classificacao = l.Residuo.Classificacao,
            UnidadeMedida = l.Residuo.UnidadeMedida,
            IdEmpresa = l.Residuo.Usuario.IdEmpresa!.Value,
            IdLocalArmazenamento = l.Residuo.IdLocalArmazenamento,
            NomeLocalArmazenamento = l.Residuo.LocalArmazenamento.Nome,
            QuantidadeInicial = l.QuantidadeInicial,
            DataGeracao = l.DataGeracao,
            StatusReaproveitamento = l.StatusReaproveitamento,
            QuantidadeLivre = l.QuantidadeInicial
                - (l.Anuncios
                    .Where(a => a.Status == StatusAnuncio.Ativo || a.Status == StatusAnuncio.Pausado)
                    .Sum(a => (decimal?)a.QuantidadeOfertada) ?? 0m)
                - (l.Anuncios
                    .Where(a => a.Status == StatusAnuncio.Encerrado)
                    .SelectMany(a => a.Negociacoes)
                    .Where(n => n.Status == StatusNegociacao.Aceita || n.Status == StatusNegociacao.Concluida)
                    .Sum(n => (decimal?)n.QuantidadeSolicitada) ?? 0m),
            PossuiAnuncios = l.Anuncios.Any(),
            PossuiNegociacoes = l.ItensNegociacao.Any()
        });

    private static string? ValidarQuantidade(decimal quantidade, string unidadeMedida)
    {
        if (quantidade <= 0)
            return "A quantidade deve ser maior que zero.";
        if (quantidade > QuantidadeMaxima)
            return "A quantidade excede o limite permitido (99.999.999,99).";
        if (decimal.Round(quantidade, 2) != quantidade)
            return "A quantidade aceita no máximo 2 casas decimais.";
        if (ValoresPermitidos.UnidadeEhContagem(unidadeMedida) && quantidade != decimal.Truncate(quantidade))
            return $"Para a unidade \"{UnidadesMedida.Unidade}\", informe um número inteiro.";
        return null;
    }

    private static string? ValidarData(DateOnly data) =>
        data > DateOnly.FromDateTime(DateTime.Today)
            ? "A data de geração não pode estar no futuro."
            : null;

    private static string MensagemStatusInvalido() =>
        $"Status de reaproveitamento inválido. Use: {string.Join(", ", ValoresPermitidos.Status)}.";

    // Só lote ELEGIVEL pode ter anúncio ativo (módulo C).
    private async Task<string?> VerificarStatusComAnuncioAtivoAsync(int idLote, string novoStatus)
    {
        if (novoStatus == StatusReaproveitamento.Elegivel)
            return null;

        var temAnuncioAtivo = await _context.Anuncios
            .AnyAsync(a => a.IdLote == idLote && a.Status == StatusAnuncio.Ativo);

        return temAnuncioAtivo
            ? $"O lote possui anúncio ativo e precisa continuar {StatusReaproveitamento.Elegivel}. Encerre o anúncio antes."
            : null;
    }
}
