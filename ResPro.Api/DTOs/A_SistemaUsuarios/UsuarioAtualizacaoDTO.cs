using System.ComponentModel.DataAnnotations;

namespace ResPro.Api.DTOs.A_SistemaUsuarios;

public class UsuarioAtualizacaoDTO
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
}