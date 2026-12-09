namespace ResPro.Api.DTOs.C_Marketplace;

public sealed record EmpresaAnuncioDto(int IdEmpresa, string? NomeFantasia, string RazaoSocial, string Cidade, string Estado);
public sealed record ResiduoAnuncioDto(int IdResiduo, string Nome, string Classificacao, string UnidadeMedida);
public sealed record LoteAnuncioDto(int IdLote);

public sealed record AnuncioDetalhadoDto(
    int IdAnuncio, int IdLote, string Titulo, string Descricao,
    decimal QuantidadeOfertada, decimal Preco, DateTime DataPublicacao,
    DateOnly? DataExpiracao, string Status, string Modalidade,
    EmpresaAnuncioDto Empresa, ResiduoAnuncioDto Residuo, LoteAnuncioDto Lote,
    string? ImagemUrl, decimal QuantidadeDisponivel);
