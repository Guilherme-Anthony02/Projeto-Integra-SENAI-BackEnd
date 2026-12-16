namespace ResPro.Api.Services.B_GestaoResiduos;

// Tipo do erro, usado pelos Controllers para escolher o código HTTP.
public enum TipoErro
{
    Nenhum,
    Validacao,      // 400 - dado inválido
    NaoEncontrado,  // 404 - registro não existe
    Conflito        // 409 - regra de negócio impede a operação
}

// Resultado de uma operação dos Services (sem dados).
public class ResultadoServico
{
    public TipoErro Tipo { get; init; }
    public string? Erro { get; init; }
    public bool Sucesso => Tipo == TipoErro.Nenhum;

    public static ResultadoServico Ok() => new();

    public static ResultadoServico Falha(TipoErro tipo, string erro) => new() { Tipo = tipo, Erro = erro };
}

// Resultado de uma operação dos Services (com dados).
public class ResultadoServico<T> : ResultadoServico
{
    public T? Dados { get; init; }

    public static ResultadoServico<T> Ok(T dados) => new() { Dados = dados };

    public new static ResultadoServico<T> Falha(TipoErro tipo, string erro) => new() { Tipo = tipo, Erro = erro };
}
