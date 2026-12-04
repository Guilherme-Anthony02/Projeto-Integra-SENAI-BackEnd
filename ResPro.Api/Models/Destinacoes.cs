namespace ResPro.Api.Models;

public partial class Destinaco
{
    public int IdDestinacao { get; set; }
    public int IdEmpresaRemetente { get; set; }
    public int IdEmpresaDestinataria { get; set; }
    public string TipoDestinacao { get; set; } = null!;
    public DateTime DataDestinacao { get; set; }

    public virtual Empresa IdEmpresaDestinatariaNavigation { get; set; } = null!;
    public virtual Empresa IdEmpresaRemetenteNavigation { get; set; } = null!;

    public virtual ICollection<Negociaco> IdNegociacaos { get; set; } = new List<Negociaco>();
}
