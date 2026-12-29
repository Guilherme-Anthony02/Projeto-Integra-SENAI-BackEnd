using System.Security.Claims;
using ResPro.Api.Constantes;

namespace ResPro.Api.Services.C_Marketplace;

public interface IUsuarioMarketplace
{
    int IdUsuario { get; }
    int IdEmpresa { get; }
    string Cargo { get; }
    bool PodeAnunciar { get; }
}

public sealed class UsuarioMarketplaceAutenticado(IHttpContextAccessor contextAccessor) : IUsuarioMarketplace
{
    private ClaimsPrincipal Usuario => contextAccessor.HttpContext?.User
        ?? throw new MarketplaceAcessoNegadoException("A identidade do usuário não está disponível.");

    public int IdUsuario => ObterId(ClaimTypes.NameIdentifier);
    public int IdEmpresa => ObterId("idEmpresa");
    public string Cargo => Usuario.FindFirstValue(ClaimTypes.Role)
        ?? throw new MarketplaceAcessoNegadoException("O cargo do usuário não está disponível.");
    public bool PodeAnunciar =>
        Cargo == Cargos.Gestor ||
        (Cargo == Cargos.Operador &&
         bool.TryParse(Usuario.FindFirstValue("podeAnunciar"), out var permitido) &&
         permitido);

    private int ObterId(string tipoClaim)
    {
        var valor = Usuario.FindFirstValue(tipoClaim);
        if (!int.TryParse(valor, out var id) || id <= 0)
            throw new MarketplaceAcessoNegadoException("A identificação do usuário ou da empresa é inválida.");

        return id;
    }
}