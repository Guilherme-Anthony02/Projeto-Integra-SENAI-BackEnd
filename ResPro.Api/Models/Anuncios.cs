namespace ResPro.Api.Models;

public partial class Anuncio
{
    public int IdAnuncio { get; set; }
    public int IdLote { get; set; }
    public string Titulo { get; set; } = null!;
    public string Descricao { get; set; } = null!;
    public decimal QuantidadeOfertada { get; set; }
    public decimal Preco { get; set; }
    public DateTime DataPublicacao { get; set; }
    public DateOnly? DataExpiracao { get; set; }
    public string Status { get; set; } = null!;
    public string Modalidade { get; set; } = null!;

    public virtual LotesResiduo IdLoteNavigation { get; set; } = null!;

    public virtual ICollection<Negociaco> Negociacos { get; set; } = new List<Negociaco>();
}
