namespace ResPro.Api.Models;

public partial class ItemNegociacao
{
    public int IdItem { get; set; }
    public int IdNegociacao { get; set; }
    public int IdLote { get; set; }
    public decimal Quantidade { get; set; }

    public virtual Negociacao Negociacao { get; set; } = null!;
    public virtual LoteResiduo Lote { get; set; } = null!;
}