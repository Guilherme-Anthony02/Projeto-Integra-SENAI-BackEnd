namespace ResPro.Api.Models;

public partial class Destinacao
{
    public int IdDestinacao { get; set; }
    public int IdEmpresaRemetente { get; set; }
    public int IdEmpresaDestinataria { get; set; }
    public string TipoDestinacao { get; set; } = null!;
    public DateTime DataDestinacao { get; set; }

    public virtual Empresa EmpresaRemetente { get; set; } = null!;
    public virtual Empresa EmpresaDestinataria { get; set; } = null!;

    public virtual ICollection<Negociacao> Negociacoes { get; set; } = new List<Negociacao>();
}