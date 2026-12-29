using Microsoft.EntityFrameworkCore;
using ResPro.Api.Constantes;
using ResPro.Api.Data;
using ResPro.Api.DTOs.B_GestaoResiduos;
using ResPro.Api.Models;
using ResPro.Api.Services.Imagens;

namespace ResPro.Api.Services.B_GestaoResiduos;

public interface IResiduoService
{
    Task<List<ResiduoRespostaDto>> ListarAsync(ResiduoFiltroDto filtro);
    Task<ResultadoServico<ResiduoRespostaDto>> ObterAsync(int id);
    Task<ResultadoServico<ResiduoRespostaDto>> CriarAsync(ResiduoCriarDto dto, CancellationToken cancellationToken = default);
    Task<ResultadoServico<ResiduoRespostaDto>> AtualizarAsync(int id, ResiduoAtualizarDto dto, CancellationToken cancellationToken = default);
    Task<ResultadoServico> AlterarAtivoAsync(int id, bool ativo);
}

// Regras de negócio dos resíduos.
public class ResiduoService : IResiduoService
{
    private readonly ResiControlContext _context;
    private readonly IImagemService _imagens;
    private readonly ILogger<ResiduoService> _logger;

    public ResiduoService(
        ResiControlContext context,
        IImagemService imagens,
        ILogger<ResiduoService> logger)
    {
        _context = context;
        _imagens = imagens;
        _logger = logger;
    }

    // ===== Consultas =====

    public async Task<List<ResiduoRespostaDto>> ListarAsync(ResiduoFiltroDto filtro)
    {
        var consulta = _context.Residuos.AsNoTracking().AsQueryable();

        if (!filtro.IncluirInativos)
            consulta = consulta.Where(r => r.Ativo == true);

        if (filtro.IdEmpresa.HasValue)
        {
            var idEmpresa = filtro.IdEmpresa.Value;
            consulta = consulta.Where(r => r.Usuario.IdEmpresa == idEmpresa);
        }

        if (filtro.IdLocalArmazenamento.HasValue)
        {
            var idLocal = filtro.IdLocalArmazenamento.Value;
            consulta = consulta.Where(r => r.IdLocalArmazenamento == idLocal);
        }

        if (!string.IsNullOrWhiteSpace(filtro.Classificacao))
        {
            var classificacao = filtro.Classificacao.Trim();
            consulta = consulta.Where(r => r.Classificacao == classificacao);
        }

        if (!string.IsNullOrWhiteSpace(filtro.Busca))
        {
            var termo = filtro.Busca.Trim();
            consulta = consulta.Where(r => r.Nome.Contains(termo) || r.Descricao.Contains(termo));
        }

        return await Projetar(consulta)
            .OrderBy(r => r.Nome)
            .ThenBy(r => r.IdResiduo)
            .ToListAsync();
    }

    public async Task<ResultadoServico<ResiduoRespostaDto>> ObterAsync(int id)
    {
        var dto = await Projetar(_context.Residuos.AsNoTracking().Where(r => r.IdResiduo == id))
            .FirstOrDefaultAsync();

        return dto is null
            ? ResultadoServico<ResiduoRespostaDto>.Falha(TipoErro.NaoEncontrado, "Resíduo não encontrado.")
            : ResultadoServico<ResiduoRespostaDto>.Ok(dto);
    }

    // ===== Cadastro =====

    public async Task<ResultadoServico<ResiduoRespostaDto>> CriarAsync(
        ResiduoCriarDto dto,
        CancellationToken cancellationToken = default)
    {
        var nome = (dto.Nome ?? string.Empty).Trim();
        var descricao = (dto.Descricao ?? string.Empty).Trim();

        var erro = ValidarCampos(nome, descricao, dto.Classificacao, dto.UnidadeMedida);
        if (erro is not null)
            return ResultadoServico<ResiduoRespostaDto>.Falha(TipoErro.Validacao, erro);

        var usuario = await _context.Usuarios.AsNoTracking()
            .FirstOrDefaultAsync(u => u.IdUsuario == dto.IdUsuario);
        if (usuario is null)
            return ResultadoServico<ResiduoRespostaDto>.Falha(TipoErro.NaoEncontrado, "Usuário não encontrado.");
        if (usuario.Ativo != true)
            return ResultadoServico<ResiduoRespostaDto>.Falha(TipoErro.Validacao, "O usuário informado está inativo.");
        if (!usuario.IdEmpresa.HasValue)
            return ResultadoServico<ResiduoRespostaDto>.Falha(TipoErro.Validacao, "O usuário informado não pertence a uma empresa.");

        var local = await _context.LocaisArmazenamento.AsNoTracking()
            .FirstOrDefaultAsync(l => l.IdLocal == dto.IdLocalArmazenamento);
        if (local is null)
            return ResultadoServico<ResiduoRespostaDto>.Falha(TipoErro.NaoEncontrado, "Local de armazenamento não encontrado.");

        var erroLocal = ValidarLocal(local, usuario.IdEmpresa.Value);
        if (erroLocal is not null)
            return ResultadoServico<ResiduoRespostaDto>.Falha(TipoErro.Validacao, erroLocal);

        var caminhoImagem = dto.Foto is null
            ? null
            : await _imagens.SalvarAsync(dto.Foto, cancellationToken);

        var residuo = new Residuo
        {
            IdUsuario = dto.IdUsuario,
            IdLocalArmazenamento = dto.IdLocalArmazenamento,
            Nome = nome,
            Descricao = descricao,
            Classificacao = dto.Classificacao,
            UnidadeMedida = dto.UnidadeMedida,
            ImagemUrl = caminhoImagem,
            DataCadastro = DateTime.Now,
            Ativo = true
        };

        _context.Residuos.Add(residuo);
        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            await RemoverImagemSemFalhar(caminhoImagem);
            throw;
        }

        return await ObterAsync(residuo.IdResiduo);
    }

    // ===== Atualização =====

    public async Task<ResultadoServico<ResiduoRespostaDto>> AtualizarAsync(
        int id,
        ResiduoAtualizarDto dto,
        CancellationToken cancellationToken = default)
    {
        var residuo = await _context.Residuos
            .Include(r => r.Usuario)
            .FirstOrDefaultAsync(r => r.IdResiduo == id);
        if (residuo is null)
            return ResultadoServico<ResiduoRespostaDto>.Falha(TipoErro.NaoEncontrado, "Resíduo não encontrado.");
        if (residuo.Ativo != true)
            return ResultadoServico<ResiduoRespostaDto>.Falha(TipoErro.Validacao, "Resíduo inativo. Reative-o antes de alterar.");
        if (!residuo.Usuario.IdEmpresa.HasValue)
            return ResultadoServico<ResiduoRespostaDto>.Falha(TipoErro.Validacao, "O usuário do resíduo não pertence a uma empresa.");

        var nome = (dto.Nome ?? string.Empty).Trim();
        var descricao = (dto.Descricao ?? string.Empty).Trim();

        var erro = ValidarCampos(nome, descricao, dto.Classificacao, dto.UnidadeMedida);
        if (erro is not null)
            return ResultadoServico<ResiduoRespostaDto>.Falha(TipoErro.Validacao, erro);

        // As quantidades dos lotes estão na unidade do resíduo, então ela não pode mudar depois.
        if (residuo.UnidadeMedida != dto.UnidadeMedida
            && await _context.LotesResiduos.AnyAsync(l => l.IdResiduo == id))
        {
            return ResultadoServico<ResiduoRespostaDto>.Falha(
                TipoErro.Conflito,
                "Não é possível trocar a unidade de medida: já existem lotes deste resíduo.");
        }

        var local = await _context.LocaisArmazenamento.AsNoTracking()
            .FirstOrDefaultAsync(l => l.IdLocal == dto.IdLocalArmazenamento);
        if (local is null)
            return ResultadoServico<ResiduoRespostaDto>.Falha(TipoErro.NaoEncontrado, "Local de armazenamento não encontrado.");

        var erroLocal = ValidarLocal(local, residuo.Usuario.IdEmpresa.Value);
        if (erroLocal is not null)
            return ResultadoServico<ResiduoRespostaDto>.Falha(TipoErro.Validacao, erroLocal);

        var imagemAnterior = residuo.ImagemUrl;
        var imagemNova = dto.Foto is null
            ? null
            : await _imagens.SalvarAsync(dto.Foto, cancellationToken);

        residuo.Nome = nome;
        residuo.Descricao = descricao;
        residuo.Classificacao = dto.Classificacao;
        residuo.UnidadeMedida = dto.UnidadeMedida;
        residuo.IdLocalArmazenamento = dto.IdLocalArmazenamento;
        residuo.ImagemUrl = imagemNova ?? imagemAnterior;

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            await RemoverImagemSemFalhar(imagemNova);
            throw;
        }

        if (imagemNova is not null && imagemAnterior is not null)
            await RemoverImagemSemFalhar(imagemAnterior);

        return await ObterAsync(id);
    }

    // ===== Ativar / inativar (o DELETE do Controller usa este método) =====

    public async Task<ResultadoServico> AlterarAtivoAsync(int id, bool ativo)
    {
        var residuo = await _context.Residuos
            .Include(r => r.LocalArmazenamento)
            .FirstOrDefaultAsync(r => r.IdResiduo == id);
        if (residuo is null)
            return ResultadoServico.Falha(TipoErro.NaoEncontrado, "Resíduo não encontrado.");

        if (!ativo)
        {
            var temAnuncioAtivo = await _context.Anuncios
                .AnyAsync(a => a.Lote.IdResiduo == id && a.Status == StatusAnuncio.Ativo);
            if (temAnuncioAtivo)
            {
                return ResultadoServico.Falha(
                    TipoErro.Conflito,
                    "Existem anúncios ativos de lotes deste resíduo. Encerre-os antes de inativar.");
            }
        }
        else if (residuo.LocalArmazenamento.Ativo != true)
        {
            return ResultadoServico.Falha(
                TipoErro.Conflito,
                "O local de armazenamento deste resíduo está inativo. Reative o local ou troque o local do resíduo.");
        }

        residuo.Ativo = ativo;
        await _context.SaveChangesAsync();

        return ResultadoServico.Ok();
    }

    // ===== Apoio =====

    private static IQueryable<ResiduoRespostaDto> Projetar(IQueryable<Residuo> consulta) =>
        consulta.Select(r => new ResiduoRespostaDto
        {
            IdResiduo = r.IdResiduo,
            IdUsuario = r.IdUsuario,
            NomeUsuario = r.Usuario.Nome,
            IdEmpresa = r.Usuario.IdEmpresa!.Value,
            IdLocalArmazenamento = r.IdLocalArmazenamento,
            NomeLocalArmazenamento = r.LocalArmazenamento.Nome,
            Nome = r.Nome,
            Descricao = r.Descricao,
            Classificacao = r.Classificacao,
            UnidadeMedida = r.UnidadeMedida,
            ImagemUrl = r.ImagemUrl,
            DataCadastro = r.DataCadastro,
            Ativo = r.Ativo == true,
            QuantidadeLotes = r.LotesResiduos.Count(),
            QuantidadeTotalLotes = r.LotesResiduos.Sum(l => (decimal?)l.QuantidadeInicial) ?? 0m
        });

    private static string? ValidarCampos(string nome, string descricao, string? classificacao, string? unidadeMedida)
    {
        if (nome.Length is < 2 or > 150)
            return "O nome deve ter entre 2 e 150 caracteres.";
        if (descricao.Length is < 1 or > 255)
            return "A descrição deve ter entre 1 e 255 caracteres.";
        if (!ValoresPermitidos.ClassificacaoValida(classificacao))
            return $"Classificação inválida. Use: {string.Join(", ", ValoresPermitidos.Classificacoes)}.";
        if (!ValoresPermitidos.UnidadeValida(unidadeMedida))
            return $"Unidade de medida inválida. Use: {string.Join(", ", ValoresPermitidos.Unidades)}.";
        return null;
    }

    // O local precisa estar ativo e ser da mesma empresa de quem cadastra o resíduo.
    private static string? ValidarLocal(LocalArmazenamento local, int idEmpresaDoResiduo)
    {
        if (local.Ativo != true)
            return "O local de armazenamento está inativo.";
        if (local.IdEmpresa != idEmpresaDoResiduo)
            return "O local de armazenamento pertence a outra empresa.";
        return null;
    }

    private async Task RemoverImagemSemFalhar(string? caminho)
    {
        if (string.IsNullOrWhiteSpace(caminho))
            return;

        try
        {
            await _imagens.RemoverAsync(caminho);
        }
        catch (Exception erro)
        {
            _logger.LogError(erro, "Não foi possível remover o arquivo de imagem {Caminho}.", caminho);
        }
    }
}
