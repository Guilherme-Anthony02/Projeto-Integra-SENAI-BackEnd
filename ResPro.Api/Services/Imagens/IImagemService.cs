using Microsoft.AspNetCore.Http;

namespace ResPro.Api.Services.Imagens;

public interface IImagemService
{
    string PastaRaiz { get; }
    Task<string> SalvarAsync(IFormFile arquivo, CancellationToken cancellationToken);
    Task RemoverAsync(string caminho);
    string? UrlPublica(string? caminho);
}