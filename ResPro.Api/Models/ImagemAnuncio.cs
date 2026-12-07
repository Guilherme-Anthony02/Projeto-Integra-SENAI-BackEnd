namespace ResPro.Api.Models;

public partial class Imagen
{
    public int IdImagem { get; set; }
    public int? IdResiduo { get; set; }
    public int? IdLote { get; set; }
    public string CaminhoRelativo { get; set; } = null!;
    public string? NomeOriginal { get; set; }
    public string TipoConteudo { get; set; } = null!;
    public ulong TamanhoBytes { get; set; }
    public int Ordem { get; set; }
    public DateTime DataUpload { get; set; }

    public virtual LotesResiduo? IdLoteNavigation { get; set; }
    public virtual Residuo? IdResiduoNavigation { get; set; }
}
