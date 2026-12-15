namespace ResPro.Api.Constantes;

// Valores do ENUM residuos.classificacao do banco de dados.
public static class ClassificacoesResiduo
{
    public const string Perigoso = "PERIGOSO";
    public const string NaoPerigoso = "NAO_PERIGOSO";
    public const string NaoClassificado = "NAO_CLASSIFICADO";

    // Lista com todos os valores (usada nas validações).
    public static readonly string[] Todas = { Perigoso, NaoPerigoso, NaoClassificado };

    public static bool EhValida(string? valor) => valor is not null && Array.IndexOf(Todas, valor) >= 0;
}
