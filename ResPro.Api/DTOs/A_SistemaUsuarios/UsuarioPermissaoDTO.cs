using System.ComponentModel.DataAnnotations;

namespace ResPro.Api.DTOs.A_SistemaUsuarios;

public class UsuarioPermissaoDTO
{
    [Required]
    public bool? PodeAnunciar { get; set; }
}