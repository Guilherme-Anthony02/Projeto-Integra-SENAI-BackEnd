namespace ResPro.Api.Services.C_Marketplace;

public interface IUsuarioMarketplace
{
    int IdUsuario { get; }
    int IdEmpresa { get; }
    string Cargo { get; }
}

public sealed class UsuarioMarketplaceProvisorio : IUsuarioMarketplace
{
    public UsuarioMarketplaceProvisorio(IConfiguration configuration)
    {
        var secao = configuration.GetSection("Marketplace:UsuarioProvisorio");
        IdUsuario = secao.GetValue<int>("IdUsuario");
        IdEmpresa = secao.GetValue<int>("IdEmpresa");
        Cargo = secao.GetValue<string>("Cargo") ?? "";
        if (IdUsuario <= 0 || IdEmpresa <= 0 || string.IsNullOrWhiteSpace(Cargo))
            throw new InvalidOperationException("Configure IdUsuario, IdEmpresa e Cargo em appsettings.Development.json.");
    }

    public int IdUsuario { get; }
    public int IdEmpresa { get; }
    public string Cargo { get; }
}

public sealed class UsuarioMarketplaceNaoConfigurado : IUsuarioMarketplace
{
    private static MarketplaceAcessoNegadoException AcessoIndisponivel() =>
        new("As ações de gestão do Marketplace exigem uma identidade de usuário configurada.");

    public int IdUsuario => throw AcessoIndisponivel();
    public int IdEmpresa => throw AcessoIndisponivel();
    public string Cargo => throw AcessoIndisponivel();
}
