using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace ResPro.Api.Services.Imagens;

public sealed class ImagemService : IImagemService
{
    private static readonly IReadOnlyDictionary<string, string[]> ContentTypes = new Dictionary<string, string[]>
    {
        [".jpg"] = ["image/jpeg"],
        [".jpeg"] = ["image/jpeg"],
        [".png"] = ["image/png"],
        [".webp"] = ["image/webp"]
    };

    public ImagemService(IOptions<ImagensOptions> options, IWebHostEnvironment environment)
    {
        PastaRaiz = Path.GetFullPath(Path.Combine(environment.ContentRootPath, options.Value.Pasta));
        _limite = options.Value.TamanhoMaximoBytes;
    }

    private readonly long _limite;
    public string PastaRaiz { get; }

    public async Task<string> SalvarAsync(IFormFile arquivo, CancellationToken cancellationToken)
    {
        if (arquivo is null || arquivo.Length == 0)
            throw new ImagemInvalidaException("Selecione uma imagem com conteúdo.");
        if (arquivo.Length > _limite)
            throw new ImagemInvalidaException("A imagem excede o tamanho máximo permitido.");

        var extensao = Path.GetExtension(arquivo.FileName).ToLowerInvariant();
        if (!ContentTypes.TryGetValue(extensao, out var tipos) || !tipos.Contains(arquivo.ContentType, StringComparer.OrdinalIgnoreCase))
            throw new ImagemInvalidaException("Formato de imagem inválido.");

        var nome = $"{Guid.NewGuid():N}{extensao}";
        var pastaUploads = Path.Combine(PastaRaiz, "uploads");
        Directory.CreateDirectory(pastaUploads);
        await using var stream = File.Create(Path.Combine(pastaUploads, nome));
        await arquivo.CopyToAsync(stream, cancellationToken);
        return $"uploads/{nome}";
    }

    public Task RemoverAsync(string caminho)
    {
        var caminhoFisico = ObterCaminhoFisico(caminho);
        if (caminhoFisico is null)
            throw new InvalidOperationException("O caminho da imagem está fora da pasta de uploads.");

        if (File.Exists(caminhoFisico))
            File.Delete(caminhoFisico);

        return Task.CompletedTask;
    }

    public string? UrlPublica(string? caminho)
    {
        if (string.IsNullOrWhiteSpace(caminho)) return null;
        if (caminho.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || caminho.StartsWith("https://", StringComparison.OrdinalIgnoreCase)) return caminho;
        return "/api/imagens/" + caminho.TrimStart('/');
    }

    private string? ObterCaminhoFisico(string caminho)
    {
        var raiz = Path.GetFullPath(PastaRaiz)
            .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
            + Path.DirectorySeparatorChar;
        var caminhoFisico = Path.GetFullPath(Path.Combine(raiz, caminho));

        return caminhoFisico.StartsWith(raiz, StringComparison.OrdinalIgnoreCase)
            ? caminhoFisico
            : null;
    }
}