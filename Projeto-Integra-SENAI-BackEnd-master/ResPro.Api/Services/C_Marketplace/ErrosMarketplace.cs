namespace ResPro.Api.Services.C_Marketplace;

public sealed class MarketplaceRegraDeNegocioException(string message) : Exception(message);
public sealed class MarketplaceNaoEncontradoException(string message) : Exception(message);
public sealed class MarketplaceAcessoNegadoException(string message) : Exception(message);
