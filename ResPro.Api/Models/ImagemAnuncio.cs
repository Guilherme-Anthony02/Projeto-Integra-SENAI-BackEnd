namespace ResPro.Api.Models;

public partial class ImagemAnuncio
{
    public int IdImagem { get; set; }
    public int IdAnuncio { get; set; }
    public string UrlImagem { get; set; } = null!;
    public int OrdemImagem { get; set; }

    public virtual Anuncio Anuncio { get; set; } = null!;
}
