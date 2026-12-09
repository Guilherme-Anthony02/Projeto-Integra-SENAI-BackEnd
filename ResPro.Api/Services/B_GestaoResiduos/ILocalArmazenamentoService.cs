using ResPro.Api.Data;
using ResPro.Api.DTOs.B_GestaoResiduos;
using ResPro.Api.Models;

namespace ResPro.Api.Services.B_GestaoResiduos
{
    public class ILocalArmazenamentoService
    {
    }
}
using Microsoft.EntityFrameworkCore;
using ResPro.Api.Data;
using ResPro.Api.DTOs.B_GestaoResiduos;
using ResPro.Api.Models;

namespace ResPro.Api.Services.B_GestaoResiduos;

public interface ILocalArmazenamentoService
{
    Task<List<LocalArmazenamentoRespostaDto>> ListarAsync(LocalArmazenamentoFiltroDto filtro);
    Task<ResultadoServico<LocalArmazenamentoRespostaDto>> ObterAsync(int id);
    Task<ResultadoServico<LocalArmazenamentoRespostaDto>> CriarAsync(LocalArmazenamentoCriarDto dto);
    Task<ResultadoServico<LocalArmazenamentoRespostaDto>> AtualizarAsync(int id, LocalArmazenamentoAtualizarDto dto);
    Task<ResultadoServico> AlterarAtivoAsync(int id, bool ativo);
}

// Regras de negócio dos locais de armazenamento.
public class LocalArmazenamentoService : ILocalArmazenamentoService
{
    private readonly ResiControlContext _context;

    public LocalArmazenamentoService(ResiControlContext context)
    {
        _context = context;
    }

    // ===== Consultas =====

    public async Task<List<LocalArmazenamentoRespostaDto>> ListarAsync(LocalArmazenamentoFiltroDto filtro)
    {
        var consulta = _context.LocaisArmazenamento.AsNoTracking().AsQueryable();

        if (!filtro.IncluirInativos)
            consulta = consulta.Where(l => l.Ativo == true);

        if (filtro.IdEmpresa.HasValue)
        {
            var idEmpresa = filtro.IdEmpresa.Value;
            consulta = consulta.Where(l => l.IdEmpresa == idEmpresa);
        }

        if (!string.IsNullOrWhiteSpace(filtro.Busca))
        {
            var termo = filtro.Busca.Trim();
            consulta = consulta.Where(l => l.Nome.Contains(termo) || l.Descricao.Contains(termo));
        }

        return await Projetar(consulta)
            .OrderBy(l => l.Nome)
            .ThenBy(l => l.IdLocal)
            .ToListAsync();
    }

    public async Task<ResultadoServico<LocalArmazenamentoRespostaDto>> ObterAsync(int id)
    {
        var dto = await Projetar(_context.LocaisArmazenamento.AsNoTracking().Where(l => l.IdLocal == id))
            .FirstOrDefaultAsync();

        return dto is null
            ? ResultadoServico<LocalArmazenamentoRespostaDto>.Falha(TipoErro.NaoEncontrado, "Local de armazenamento não encontrado.")
            : ResultadoServico<LocalArmazenamentoRespostaDto>.Ok(dto);
    }

    // ===== Cadastro =====

    public async Task<ResultadoServico<LocalArmazenamentoRespostaDto>> CriarAsync(LocalArmazenamentoCriarDto dto)
    {
        var nome = (dto.Nome ?? string.Empty).Trim();
        var descricao = (dto.Descricao ?? string.Empty).Trim();

        var erro = ValidarCampos(nome, descricao);
        if (erro is not null)
            return ResultadoServico<LocalArmazenamentoRespostaDto>.Falha(TipoErro.Validacao, erro);

        var empresa = await _context.Empresas.AsNoTracking()
            .FirstOrDefaultAsync(e => e.IdEmpresa == dto.IdEmpresa);
        if (empresa is null)
            return ResultadoServico<LocalArmazenamentoRespostaDto>.Falha(TipoErro.NaoEncontrado, "Empresa não encontrada.");
        if (empresa.Ativo != true)
            return ResultadoServico<LocalArmazenamentoRespostaDto>.Falha(TipoErro.Validacao, "A empresa informada está inativa.");

        if (await NomeJaExisteAsync(dto.IdEmpresa, nome, null))
            return ResultadoServico<LocalArmazenamentoRespostaDto>.Falha(TipoErro.Conflito, "Já existe um local ativo com esse nome na empresa.");

        var local = new LocalArmazenamento
        {
            IdEmpresa = dto.IdEmpresa,
            Nome = nome,
            Descricao = descricao,
            Ativo = true
        };

        _context.LocaisArmazenamento.Add(local);
        await _context.SaveChangesAsync();

        return await ObterAsync(local.IdLocal);
    }

    // ===== Atualização =====

    public async Task<ResultadoServico<LocalArmazenamentoRespostaDto>> AtualizarAsync(int id, LocalArmazenamentoAtualizarDto dto)
    {
        var local = await _context.LocaisArmazenamento.FirstOrDefaultAsync(l => l.IdLocal == id);
        if (local is null)
            return ResultadoServico<LocalArmazenamentoRespostaDto>.Falha(TipoErro.NaoEncontrado, "Local de armazenamento não encontrado.");
        if (local.Ativo != true)
            return ResultadoServico<LocalArmazenamentoRespostaDto>.Falha(TipoErro.Validacao, "Local inativo. Reative-o antes de alterar.");

        var nome = (dto.Nome ?? string.Empty).Trim();
        var descricao = (dto.Descricao ?? string.Empty).Trim();

        var erro = ValidarCampos(nome, descricao);
        if (erro is not null)
            return ResultadoServico<LocalArmazenamentoRespostaDto>.Falha(TipoErro.Validacao, erro);

        if (await NomeJaExisteAsync(local.IdEmpresa, nome, id))
            return ResultadoServico<LocalArmazenamentoRespostaDto>.Falha(TipoErro.Conflito, "Já existe um local ativo com esse nome na empresa.");

        local.Nome = nome;
        local.Descricao = descricao;

        await _context.SaveChangesAsync();

        return await ObterAsync(id);
    }

    // ===== Ativar / inativar (o DELETE do Controller usa este método) =====

    public async Task<ResultadoServico> AlterarAtivoAsync(int id, bool ativo)
    {
        var local = await _context.LocaisArmazenamento.FirstOrDefaultAsync(l => l.IdLocal == id);
        if (local is null)
            return ResultadoServico.Falha(TipoErro.NaoEncontrado, "Local de armazenamento não encontrado.");

        if (!ativo)
        {
            var quantidade = await _context.Residuos
                .CountAsync(r => r.IdLocalArmazenamento == id && r.Ativo == true);
            if (quantidade > 0)
            {
                return ResultadoServico.Falha(
                    TipoErro.Conflito,
                    $"O local ainda guarda {quantidade} resíduo(s) ativo(s). Mude-os de local antes de inativar.");
            }
        }
        else if (await NomeJaExisteAsync(local.IdEmpresa, local.Nome, id))
        {
            return ResultadoServico.Falha(
                TipoErro.Conflito,
                "Já existe outro local ativo com esse nome na empresa. Renomeie um deles antes de reativar.");
        }

        local.Ativo = ativo;
        await _context.SaveChangesAsync();

        return ResultadoServico.Ok();
    }

    // ===== Apoio =====

    private static IQueryable<LocalArmazenamentoRespostaDto> Projetar(IQueryable<LocalArmazenamento> consulta) =>
        consulta.Select(l => new LocalArmazenamentoRespostaDto
        {
            IdLocal = l.IdLocal,
            IdEmpresa = l.IdEmpresa,
            Nome = l.Nome,
            Descricao = l.Descricao,
            Ativo = l.Ativo == true,
            QuantidadeResiduos = l.Residuos.Count(r => r.Ativo == true)
        });

    private static string? ValidarCampos(string nome, string descricao)
    {
        if (nome.Length is < 2 or > 100)
            return "O nome deve ter entre 2 e 100 caracteres.";
        if (descricao.Length is < 1 or > 255)
            return "A descrição deve ter entre 1 e 255 caracteres.";
        return null;
    }

    // Nome repetido na mesma empresa (entre os locais ativos, sem diferenciar maiúsculas).
    private Task<bool> NomeJaExisteAsync(int idEmpresa, string nome, int? ignorarId)
    {
        var nomeMinusculo = nome.ToLower();
        return _context.LocaisArmazenamento.AnyAsync(l =>
            l.IdEmpresa == idEmpresa
            && l.Ativo == true
            && l.Nome.ToLower() == nomeMinusculo
            && (ignorarId == null || l.IdLocal != ignorarId));
    }
}
