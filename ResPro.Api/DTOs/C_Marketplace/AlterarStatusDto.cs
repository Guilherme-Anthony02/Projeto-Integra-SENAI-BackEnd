using System.ComponentModel.DataAnnotations;

namespace ResPro.Api.DTOs.C_Marketplace;

public sealed class AlterarStatusDto
{
    [Required] public string Status { get; init; } = "";
}
