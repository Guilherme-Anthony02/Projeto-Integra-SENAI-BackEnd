namespace ResPro.Api.Models;

public partial class Mensagen
{
    public int IdMensagem { get; set; }
    public int IdNegociacao { get; set; }
    public int IdUsuario { get; set; }
    public string Mensagem { get; set; } = null!;
    public DateTime DataEnvio { get; set; }

    public virtual Negociaco IdNegociacaoNavigation { get; set; } = null!;
    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}
