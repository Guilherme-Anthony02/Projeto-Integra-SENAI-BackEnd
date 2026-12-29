using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResPro.Api.Constantes;
using ResPro.Api.Services.Imagens;

namespace ResPro.Api.Controllers;

[ApiController]
[Route(RotasApi.Imagens)]
public sealed class ImagensController(IImagemService imagens) : ControllerBase
{
    private static readonly IReadOnlyDictionary<string, string> ContentTypes =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            [".jpg"] = "image/jpeg",
            [".jpeg"] = "image/jpeg",
            [".png"] = "image/png",
            [".webp"] = "image/webp"
        };

    [AllowAnonymous]
    [HttpGet("{**caminho}")]
    public IActionResult Obter(string caminho)
    {
        var raiz = Path.GetFullPath(imagens.PastaRaiz)
            .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
            + Path.DirectorySeparatorChar;
        var arquivo = Path.GetFullPath(Path.Combine(raiz, caminho));

        if (!arquivo.StartsWith(raiz, StringComparison.OrdinalIgnoreCase))
            return BadRequest();

        if (!ContentTypes.TryGetValue(Path.GetExtension(arquivo), out var contentType))
            return BadRequest();

        if (!System.IO.File.Exists(arquivo))
            return NotFound();

        return PhysicalFile(arquivo, contentType);
    }
}
