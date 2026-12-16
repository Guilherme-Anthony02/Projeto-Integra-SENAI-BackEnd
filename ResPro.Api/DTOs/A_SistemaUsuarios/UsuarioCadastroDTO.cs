using System.ComponentModel.DataAnnotations;

namespace ResPro.Api.DTOs.A_SistemaUsuarios;

public class UsuarioCadastroDTO
{
    [Required]
    [MaxLength(150)]
    public string Nome { get; set; } = null!;

    [Required]
    [RegularExpression(@"^\d{11}$",
        ErrorMessage = "O CPF deve possuir 11 números.")]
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
        ErrorMessage = "A senha deve possuir letras maiúsculas, minúsculas, números e caracteres especiais.")]
    public string Senha { get; set; } = null!;

    public bool PodeAnunciar { get; set; } = false;
}