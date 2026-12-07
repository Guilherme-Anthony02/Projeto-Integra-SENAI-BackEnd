namespace ResPro.Api.Models;

public partial class LotesResiduo
{
    public int IdLote { get; set; }
    public int IdResiduo { get; set; }
    public decimal QuantidadeInicial { get; set; }
    public DateOnly DataGeracao { get; set; }
    public string StatusReaproveitamento { get; set; } = null!;

    public virtual Residuo IdResiduoNavigation { get; set; } = null!;

    public virtual ICollection<Anuncio> Anuncios { get; set; } = new List<Anuncio>();
    public virtual ICollection<Imagen> Imagens { get; set; } = new List<Imagen>();
    public virtual ICollection<ItensNegociacao> ItensNegociacaos { get; set; } = new List<ItensNegociacao>();
}
