namespace ResPro.Api.Models;

public partial class LoteResiduo
{
    public int IdLote { get; set; }
    public int IdResiduo { get; set; }
    public int IdLocalArmazenamento { get; set; }
    public decimal QuantidadeInicial { get; set; }
    public DateOnly DataGeracao { get; set; }
    public string StatusReaproveitamento { get; set; } = null!;

    public virtual Residuo Residuo { get; set; } = null!;
    public virtual LocalArmazenamento LocalArmazenamento { get; set; } = null!;
    public virtual ICollection<ImagemLote> Imagens { get; set; } = new List<ImagemLote>();

    public virtual ICollection<Anuncio> Anuncios { get; set; } = new List<Anuncio>();
    public virtual ICollection<ItemNegociacao> ItensNegociacao { get; set; } = new List<ItemNegociacao>();
}
