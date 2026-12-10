using System.ComponentModel.DataAnnotations;

namespace ResPro.Api.DTOs.C_Marketplace;

public sealed class NovoAnuncioDto : IValidatableObject
{
    [Range(1, int.MaxValue, ErrorMessage = "Informe o lote.")] public int IdLote { get; init; }
    [Required, MaxLength(150)] public string Titulo { get; init; } = "";
    [Required] public string Descricao { get; init; } = "";
    public decimal QuantidadeOfertada { get; init; }
    public decimal Preco { get; init; }
    public DateOnly? DataExpiracao { get; init; }
    [Required] public string Modalidade { get; init; } = "";

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (QuantidadeOfertada <= 0 || QuantidadeOfertada > 99_999_999.99m || QuantidadeOfertada != decimal.Round(QuantidadeOfertada, 2))
            yield return new ValidationResult("A quantidade ofertada deve ser maior que zero e não exceder 99.999.999,99.", [nameof(QuantidadeOfertada)]);
        if (Preco < 0 || Preco > 99_999_999.99m || Preco != decimal.Round(Preco, 2))
            yield return new ValidationResult("O preço deve estar entre zero e 99.999.999,99.", [nameof(Preco)]);
    }
}
