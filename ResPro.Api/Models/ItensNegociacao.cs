namespace ResPro.Api.Models;

public partial class ItensNegociacao
{
    public int IdItem { get; set; }
    public int IdNegociacao { get; set; }
    public int IdLote { get; set; }
    public decimal Quantidade { get; set; }

    public virtual LotesResiduo IdLoteNavigation { get; set; } = null!;
    public virtual Negociaco IdNegociacaoNavigation { get; set; } = null!;
}
