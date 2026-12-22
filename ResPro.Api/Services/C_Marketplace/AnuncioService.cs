using Microsoft.EntityFrameworkCore;
using ResPro.Api.Constantes;
using ResPro.Api.Data;
using ResPro.Api.DTOs.C_Marketplace;
using ResPro.Api.Models;
using ResPro.Api.Services.Imagens;

namespace ResPro.Api.Services.C_Marketplace;

public sealed class AnuncioService(ResiControlContext db, IUsuarioMarketplace usuario, IImagemService imagens) : IAnuncioService
{
    private sealed record AnuncioBase(int IdAnuncio, int IdLote, string Titulo, string Descricao,
        decimal QuantidadeOfertada, decimal Preco, DateTime DataPublicacao, DateOnly? DataExpiracao,
        string Status, string Modalidade, EmpresaAnuncioDto Empresa, ResiduoAnuncioDto Residuo,
        LoteAnuncioDto Lote, decimal QuantidadeDisponivel);

    private static IQueryable<AnuncioBase> ProjetarDetalhes(IQueryable<Anuncio> consulta) => consulta.Select(a => new AnuncioBase(
        a.IdAnuncio, a.IdLote, a.Titulo, a.Descricao, a.QuantidadeOfertada, a.Preco,
        a.DataPublicacao, a.DataExpiracao, a.Status, a.Modalidade,
        new EmpresaAnuncioDto(a.Lote.Residuo.LocalArmazenamento.Empresa.IdEmpresa,
            a.Lote.Residuo.LocalArmazenamento.Empresa.NomeFantasia, a.Lote.Residuo.LocalArmazenamento.Empresa.RazaoSocial,
            a.Lote.Residuo.LocalArmazenamento.Empresa.Cidade, a.Lote.Residuo.LocalArmazenamento.Empresa.Estado),
        new ResiduoAnuncioDto(a.Lote.Residuo.IdResiduo, a.Lote.Residuo.Nome,
            a.Lote.Residuo.Classificacao, a.Lote.Residuo.UnidadeMedida),
        new LoteAnuncioDto(a.Lote.IdLote),
        a.QuantidadeOfertada - (a.Negociacoes.Where(n => n.Status == StatusNegociacao.Pendente
                || n.Status == StatusNegociacao.Aceita || n.Status == StatusNegociacao.Concluida)
            .Sum(n => (decimal?)n.QuantidadeSolicitada) ?? 0)));

    private async Task<List<AnuncioDetalhadoDto>> MapearAsync(List<AnuncioBase> anuncios, CancellationToken ct)
    {
        var ids = anuncios.Select(a => a.IdAnuncio).ToArray();
        var fotos = await db.ImagensAnuncios.AsNoTracking()
            .Where(i => ids.Contains(i.IdAnuncio))
            .OrderBy(i => i.OrdemImagem).ThenBy(i => i.IdImagem)
            .Select(i => new { i.IdAnuncio, i.UrlImagem })
            .ToListAsync(ct);
        var primeira = fotos.GroupBy(f => f.IdAnuncio).ToDictionary(g => g.Key, g => g.First().UrlImagem);
        return anuncios.Select(a => new AnuncioDetalhadoDto(a.IdAnuncio, a.IdLote, a.Titulo, a.Descricao,
            a.QuantidadeOfertada, a.Preco, a.DataPublicacao, a.DataExpiracao, a.Status, a.Modalidade,
            a.Empresa, a.Residuo, a.Lote, ObterImagemUrl(primeira.GetValueOrDefault(a.IdAnuncio)), a.QuantidadeDisponivel)).ToList();
    }

    private string? ObterImagemUrl(string? caminho) => imagens.UrlPublica(caminho);

    public async Task<IReadOnlyList<AnuncioDetalhadoDto>> ListarAsync(CancellationToken ct)
    {
        var hoje = DateOnly.FromDateTime(DateTime.Today);
        var consulta = db.Anuncios.AsNoTracking()
            .Where(a => a.Status == StatusAnuncio.Ativo && (a.DataExpiracao == null || a.DataExpiracao >= hoje))
            .Where(a => a.QuantidadeOfertada - (a.Negociacoes
                .Where(n => n.Status == StatusNegociacao.Pendente
                    || n.Status == StatusNegociacao.Aceita || n.Status == StatusNegociacao.Concluida)
                .Sum(n => (decimal?)n.QuantidadeSolicitada) ?? 0) > 0)
            .OrderByDescending(a => a.DataPublicacao);
        var anuncios = await ProjetarDetalhes(consulta).ToListAsync(ct);
        var resultados = await MapearAsync(anuncios, ct);
        return resultados;
    }

    public async Task<AnuncioDetalhadoDto> BuscarAsync(int id, CancellationToken ct)
    {
        var anuncio = await ProjetarDetalhes(db.Anuncios.AsNoTracking().Where(a => a.IdAnuncio == id)).FirstOrDefaultAsync(ct)
            ?? throw new MarketplaceNaoEncontradoException("Anúncio não encontrado.");
        return (await MapearAsync([anuncio], ct))[0];
    }

    public async Task<IReadOnlyList<AnuncioDetalhadoDto>> MeusAsync(CancellationToken ct)
    {
        ExigirPermissaoDeAnuncio();
        var anuncios = await ProjetarDetalhes(db.Anuncios.AsNoTracking()
            .Where(a => a.Lote.Residuo.LocalArmazenamento.IdEmpresa == usuario.IdEmpresa)
            .OrderByDescending(a => a.DataPublicacao)).ToListAsync(ct);
        return await MapearAsync(anuncios, ct);
    }

    public async Task<AnuncioDetalhadoDto> PublicarAsync(NovoAnuncioDto dto, CancellationToken ct)
    {
        ExigirPermissaoDeAnuncio();
        if (!new[] { ModalidadesAnuncio.Venda, ModalidadesAnuncio.Doacao, ModalidadesAnuncio.Troca }.Contains(dto.Modalidade))
            throw new MarketplaceRegraDeNegocioException("Modalidade inválida.");
        if (dto.Modalidade == ModalidadesAnuncio.Venda && dto.Preco <= 0)
            throw new MarketplaceRegraDeNegocioException("Venda exige preço maior que zero.");
        if (dto.DataExpiracao < DateOnly.FromDateTime(DateTime.Today))
            throw new MarketplaceRegraDeNegocioException("A data de expiração não pode estar no passado.");

        await using var transacao = await db.Database.BeginTransactionAsync(ct);
        var lote = await db.LotesResiduos
            .FromSqlInterpolated($"SELECT * FROM lotes_residuos WHERE id_lote = {dto.IdLote} FOR UPDATE")
            .FirstOrDefaultAsync(ct)
            ?? throw new MarketplaceNaoEncontradoException("Lote não encontrado.");
        var idEmpresaDoLote = await db.LotesResiduos.AsNoTracking()
            .Where(l => l.IdLote == lote.IdLote)
            .Select(l => l.Residuo.LocalArmazenamento.IdEmpresa)
            .SingleAsync(ct);
        if (idEmpresaDoLote != usuario.IdEmpresa)
            throw new MarketplaceAcessoNegadoException("O lote não pertence à sua empresa.");
        if (lote.StatusReaproveitamento != StatusReaproveitamento.Elegivel)
            throw new MarketplaceRegraDeNegocioException("Só lotes elegíveis podem ser anunciados.");
        if (dto.QuantidadeOfertada > await QuantidadeLivreAsync(lote, ct))
            throw new MarketplaceRegraDeNegocioException("A quantidade ofertada excede a quantidade livre do lote.");

        var anuncio = new Anuncio
        {
            IdLote = lote.IdLote,
            Titulo = dto.Titulo,
            Descricao = dto.Descricao,
            QuantidadeOfertada = dto.QuantidadeOfertada,
            Preco = dto.Modalidade == ModalidadesAnuncio.Doacao ? 0 : dto.Preco,
            DataPublicacao = DateTime.Now,
            DataExpiracao = dto.DataExpiracao,
            Status = StatusAnuncio.Ativo,
            Modalidade = dto.Modalidade
        };
        db.Anuncios.Add(anuncio);
        await db.SaveChangesAsync(ct);
        await transacao.CommitAsync(ct);
        return await BuscarAsync(anuncio.IdAnuncio, ct);
    }

    public async Task AdicionarFotoAsync(int id, IFormFile foto, CancellationToken ct)
    {
        ExigirPermissaoDeAnuncio();
        var idEmpresa = await db.Anuncios.AsNoTracking()
            .Where(a => a.IdAnuncio == id)
            .Select(a => (int?)a.Lote.Residuo.LocalArmazenamento.IdEmpresa)
            .FirstOrDefaultAsync(ct)
            ?? throw new MarketplaceNaoEncontradoException("Anúncio não encontrado.");
        if (idEmpresa != usuario.IdEmpresa)
            throw new MarketplaceAcessoNegadoException("O anúncio não pertence à sua empresa.");

        var ordem = await db.ImagensAnuncios.Where(i => i.IdAnuncio == id)
            .MaxAsync(i => (int?)i.OrdemImagem, ct) ?? 0;
        var caminho = await imagens.SalvarAsync(foto, ct);
        db.ImagensAnuncios.Add(new ImagemAnuncio { IdAnuncio = id, UrlImagem = caminho, OrdemImagem = ordem + 1 });
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch
        {
            await imagens.RemoverAsync(caminho);
            throw;
        }
    }

    public async Task AlterarStatusAsync(int id, string status, CancellationToken ct)
    {
        ExigirPermissaoDeAnuncio();
        if (!new[] { StatusAnuncio.Ativo, StatusAnuncio.Pausado, StatusAnuncio.Encerrado }.Contains(status))
            throw new MarketplaceRegraDeNegocioException("Status inválido.");
        var resultado = await db.Anuncios
            .Where(a => a.IdAnuncio == id)
            .Select(a => new { Anuncio = a, IdEmpresa = a.Lote.Residuo.LocalArmazenamento.IdEmpresa })
            .FirstOrDefaultAsync(ct)
            ?? throw new MarketplaceNaoEncontradoException("Anúncio não encontrado.");
        if (resultado.IdEmpresa != usuario.IdEmpresa)
            throw new MarketplaceAcessoNegadoException("O anúncio não pertence à sua empresa.");
        var anuncio = resultado.Anuncio;
        var permitido = (anuncio.Status == StatusAnuncio.Ativo && status is StatusAnuncio.Pausado or StatusAnuncio.Encerrado)
            || (anuncio.Status == StatusAnuncio.Pausado && status is StatusAnuncio.Ativo or StatusAnuncio.Encerrado);
        if (!permitido) throw new MarketplaceRegraDeNegocioException("Transição de status inválida.");
        anuncio.Status = status;
        await db.SaveChangesAsync(ct);
    }

    private async Task<decimal> QuantidadeLivreAsync(LoteResiduo lote, CancellationToken ct)
    {
        // Anúncio ATIVO/PAUSADO reserva a quantidade ofertada inteira.
        var emAnuncioAberto = await db.Anuncios.AsNoTracking()
            .Where(a => a.IdLote == lote.IdLote && (a.Status == StatusAnuncio.Ativo || a.Status == StatusAnuncio.Pausado))
            .SumAsync(a => (decimal?)a.QuantidadeOfertada, ct) ?? 0;
        // Anúncio ENCERRADO só mantém descontado o que já foi aceito/concluído (material consumido).
        var consumidoEmEncerrados = await db.Negociacoes.AsNoTracking()
            .Where(n => n.Anuncio.IdLote == lote.IdLote && n.Anuncio.Status == StatusAnuncio.Encerrado
                && (n.Status == StatusNegociacao.Aceita || n.Status == StatusNegociacao.Concluida))
            .SumAsync(n => (decimal?)n.QuantidadeSolicitada, ct) ?? 0;
        return lote.QuantidadeInicial - emAnuncioAberto - consumidoEmEncerrados;
    }

    private void ExigirPermissaoDeAnuncio()
    {
        if (!usuario.PodeAnunciar)
            throw new MarketplaceAcessoNegadoException("Seu usuário não tem permissão para gerenciar anúncios.");
    }
}