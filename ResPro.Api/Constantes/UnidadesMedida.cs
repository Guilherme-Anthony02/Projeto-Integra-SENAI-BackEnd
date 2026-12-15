namespace ResPro.Api.Constantes;

// Valores do ENUM residuos.unidade_medida do banco de dados.
public static class UnidadesMedida
{
    public const string Quilograma = "kg";
    public const string Tonelada = "t";
    public const string Litro = "L";
    public const string MetroCubico = "m3";
    public const string Unidade = "unidade";

    // Lista com todos os valores (usada nas validações).
    public static readonly string[] Todas = { Quilograma, Tonelada, Litro, MetroCubico, Unidade };

    public static bool EhValida(string? valor) => valor is not null && Array.IndexOf(Todas, valor) >= 0;

    // Resíduos contados em "unidade" só aceitam quantidades inteiras.
    public static bool EhContagem(string? valor) => valor == Unidade;
}
