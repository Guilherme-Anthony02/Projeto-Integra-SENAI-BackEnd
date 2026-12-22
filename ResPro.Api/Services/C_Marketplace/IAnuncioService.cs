using ResPro.Api.DTOs.C_Marketplace;

namespace ResPro.Api.Services.C_Marketplace;

public interface IAnuncioService
{
    Task<IReadOnlyList<AnuncioDetalhadoDto>> ListarAsync(CancellationToken cancellationToken);
    Task<AnuncioDetalhadoDto> BuscarAsync(int id, CancellationToken cancellationToken);
    Task<IReadOnlyList<AnuncioDetalhadoDto>> MeusAsync(CancellationToken cancellationToken);
    Task AdicionarFotoAsync(int id, Microsoft.AspNetCore.Http.IFormFile foto, CancellationToken cancellationToken);
    Task<AnuncioDetalhadoDto> PublicarAsync(NovoAnuncioDto dto, CancellationToken cancellationToken);
    Task AlterarStatusAsync(int id, string status, CancellationToken cancellationToken);
}