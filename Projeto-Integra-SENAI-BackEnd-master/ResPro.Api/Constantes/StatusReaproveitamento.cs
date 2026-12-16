namespace ResPro.Api.Constantes;

// Valores do ENUM lotes_residuos.status_reaproveitamento do banco de dados.
public static class StatusReaproveitamento
{
    public const string Pendente = "PENDENTE";
    public const string Elegivel = "ELEGIVEL";
    public const string NaoElegivel = "NAO_ELEGIVEL";

    // Lista com todos os valores (usada nas validações).
    public static readonly string[] Todos = { Pendente, Elegivel, NaoElegivel };

    public static bool EhValido(string? valor) => valor is not null && Array.IndexOf(Todos, valor) >= 0;
}
