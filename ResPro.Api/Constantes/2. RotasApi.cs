namespace ResPro.Api.Constantes;

// Padronização das rotas principais da API.
public static class RotasApi
{
    // A - Sistema e usuários
    public const string Empresas = "api/empresas";
    public const string Usuarios = "api/usuarios";
    public const string Auth = "api/auth";

    // B - Gestão de resíduos
    public const string Residuos = "api/residuos";
    public const string Lotes = "api/lotes";
    public const string LocaisArmazenamento = "api/locais-armazenamento";

    // C - Marketplace
    public const string Anuncios = "api/anuncios";
    public const string ImagensAnuncios = "api/imagens-anuncios";
    public const string Imagens = "api/imagens";

    // D - Negociações
    public const string Negociacoes = "api/negociacoes";
    public const string Mensagens = "api/mensagens";
    public const string Destinacoes = "api/destinacoes";
    public const string ItensNegociacao = "api/itens-negociacao";

    // Testes
    public const string Teste = "api/teste";
}