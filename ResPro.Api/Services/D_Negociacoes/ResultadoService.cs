
namespace ResPro.Api.Services.D_Negociacoes;

// Padroniza os retornos dos Services.
public class ResultadoServico<T>
{
    public bool Sucesso { get; private set; }
    public int Codigo { get; private set; }
    public string? Mensagem { get; private set; }
    public T? Dados { get; private set; }

    private ResultadoServico(
        bool sucesso,
        int codigo,
        string? mensagem,
        T? dados)
    {
        Sucesso = sucesso;
        Codigo = codigo;
        Mensagem = mensagem;
        Dados = dados;
    }

    public static ResultadoServico<T> Ok(T dados)
        => new(true, 200, null, dados);

    public static ResultadoServico<T> Criado(T dados)
        => new(true, 201, null, dados);

    public static ResultadoServico<T> Falha(int codigo, string mensagem)
        => new(false, codigo, mensagem, default);
}
