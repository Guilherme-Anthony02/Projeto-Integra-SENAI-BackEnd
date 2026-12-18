using System.ComponentModel.DataAnnotations;

namespace ResPro.Api.DTOs.B_GestaoResiduos;

// Dados enviados para formar um lote de um resíduo.
public class LoteCriarDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Informe o resíduo do lote.")]
    public int IdResiduo { get; set; }

    [Range(0.01, 99999999.99, ErrorMessage = "A quantidade deve estar entre 0,01 e 99.999.999,99.")]
    public decimal QuantidadeInicial { get; set; }

    // Se não for enviada, usa a data de hoje.
    public DateOnly? DataGeracao { get; set; }

    // Se não for enviado, o lote nasce como PENDENTE (ver StatusReaproveitamento).
    public string? StatusReaproveitamento { get; set; }
}

// Dados enviados para atualizar um lote.
public class LoteAtualizarDto
{
    [Range(0.01, 99999999.99, ErrorMessage = "A quantidade deve estar entre 0,01 e 99.999.999,99.")]
    public decimal QuantidadeInicial { get; set; }

    [Required(ErrorMessage = "Informe a data de geração do lote.")]
    public DateOnly? DataGeracao { get; set; }

    [Required(ErrorMessage = "Informe o status de reaproveitamento.")]
    public string StatusReaproveitamento { get; set; } = null!;
}

// Corpo do PATCH que muda só o status de reaproveitamento.
public class AlterarStatusLoteDto
{
    [Required(ErrorMessage = "Informe o status de reaproveitamento.")]
    public string StatusReaproveitamento { get; set; } = null!;
}

// Filtros opcionais da listagem (enviados na query string).
public class LoteFiltroDto
{
    public int? IdEmpresa { get; set; }
    public int? IdResiduo { get; set; }
    public string? StatusReaproveitamento { get; set; }
    public DateOnly? DataInicial { get; set; }
    public DateOnly? DataFinal { get; set; }

    // Por padrão só aparecem lotes de resíduos ativos.
    public bool IncluirResiduosInativos { get; set; }
}

// Dados devolvidos para o front-end.
public class LoteRespostaDto
{
    public int IdLote { get; set; }
    public int IdResiduo { get; set; }
    public string NomeResiduo { get; set; } = null!;
    public string Classificacao { get; set; } = null!;
    public string UnidadeMedida { get; set; } = null!;
    public int IdEmpresa { get; set; }
    public int IdLocalArmazenamento { get; set; }
    public string NomeLocalArmazenamento { get; set; } = null!;
    public decimal QuantidadeInicial { get; set; }
    public DateOnly DataGeracao { get; set; }
    public string StatusReaproveitamento { get; set; } = null!;
    public decimal QuantidadeLivre { get; set; }

    // Indicam se o lote já foi usado em anúncios (módulo C) ou negociações (módulo D).
    public bool PossuiAnuncios { get; set; }
    public bool PossuiNegociacoes { get; set; }
}
