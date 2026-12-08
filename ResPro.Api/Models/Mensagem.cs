namespace ResPro.Api.Models;

public partial class Mensagem
{
    public int IdMensagem { get; set; }
    public int IdNegociacao { get; set; }
    public int IdUsuario { get; set; }
    public string Conteudo { get; set; } = null!;
    public DateTime DataEnvio { get; set; }

    public virtual Negociacao Negociacao { get; set; } = null!;
    public virtual Usuario Usuario { get; set; } = null!;
}