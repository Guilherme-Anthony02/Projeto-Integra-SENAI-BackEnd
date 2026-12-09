namespace ResPro.Api.Models;

public partial class ImagemLote
{
    public int IdImagem { get; set; }
    public int IdLote { get; set; }
    public string CaminhoImagem { get; set; } = null!;
    public int OrdemImagem { get; set; }

    public virtual LoteResiduo Lote { get; set; } = null!;
}
