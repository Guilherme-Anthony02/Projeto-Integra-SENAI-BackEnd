using System.ComponentModel.DataAnnotations;

namespace ResPro.Api.DTOs.A_SistemaUsuarios;

public class GestorCadastroDTO
{
    [Required]
    [MaxLength(150)]
    public string Nome { get; set; } = null!;

    [Required]
    [RegularExpression(@"^[0-9]{11}$")]
    public string Cpf { get; set; } = null!;

    [Required]
    [EmailAddress]
    [MaxLength(150)]
    public string Email { get; set; } = null!;

    [Required]
    [MaxLength(20)]
    public string Telefone { get; set; } = null!;

    [Required]
    [StringLength(128, MinimumLength = 8)]
    [RegularExpression(
        @"^(?=.*[A-Z])(?=.*[a-z])(?=.*[0-9])(?=.*[^a-zA-Z0-9\s]).{8,}$",
        ErrorMessage = "A senha deve conter letras maiúsculas, minúsculas, números e caracteres especiais."
    )]
    public string Senha { get; set; } = null!;
}