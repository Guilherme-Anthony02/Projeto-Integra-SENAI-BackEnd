using System.ComponentModel.DataAnnotations;

namespace ResPro.Api.DTOs.A_SistemaUsuarios;

public class UsuarioStatusDTO
{
    [Required]
    public bool? Ativo { get; set; }
}