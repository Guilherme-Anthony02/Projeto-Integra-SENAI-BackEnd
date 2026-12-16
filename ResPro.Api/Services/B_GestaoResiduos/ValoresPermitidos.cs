using ResPro.Api.Constantes;

namespace ResPro.Api.Services.B_GestaoResiduos;

// Listas e validações do módulo B, montadas a partir das constantes originais
// (a pasta Constantes não foi alterada).
public static class ValoresPermitidos
{
    public static readonly string[] Classificacoes =
    {
        ClassificacoesResiduo.Perigoso,
        ClassificacoesResiduo.NaoPerigoso,
        ClassificacoesResiduo.NaoClassificado
    };

    public static readonly string[] Unidades =
    {
        UnidadesMedida.Quilograma,
        UnidadesMedida.Tonelada,
        UnidadesMedida.Litro,
        UnidadesMedida.MetroCubico,
        UnidadesMedida.Unidade
    };

    public static readonly string[] Status =
    {
        StatusReaproveitamento.Pendente,
        StatusReaproveitamento.Elegivel,
        StatusReaproveitamento.NaoElegivel
    };

    public static bool ClassificacaoValida(string? valor) => valor is not null && Array.IndexOf(Classificacoes, valor) >= 0;

    public static bool UnidadeValida(string? valor) => valor is not null && Array.IndexOf(Unidades, valor) >= 0;

    public static bool StatusValido(string? valor) => valor is not null && Array.IndexOf(Status, valor) >= 0;

    // Resíduos contados em "unidade" só aceitam quantidades inteiras.
    public static bool UnidadeEhContagem(string? valor) => valor == UnidadesMedida.Unidade;
}
