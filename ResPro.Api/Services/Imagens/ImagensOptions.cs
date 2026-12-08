namespace ResPro.Api.Services.Imagens;

public sealed class ImagensOptions
{
    public string Pasta { get; set; } = "../imagens";
    public long TamanhoMaximoBytes { get; set; } = 5_242_880;
}
