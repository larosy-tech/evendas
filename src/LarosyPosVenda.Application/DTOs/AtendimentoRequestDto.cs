using System.ComponentModel.DataAnnotations;

namespace LarosyPosVenda.Application.DTOs;

public class AtendimentoRequestDto
{
    [Required(ErrorMessage = "O nome do cliente é obrigatório.")]
    [MaxLength(100)]
    public string ClienteNome { get; set; } = string.Empty;

    [Required(ErrorMessage = "A descrição é obrigatória.")]
    [MaxLength(500)]
    public string Descricao { get; set; } = string.Empty;

    public string Status { get; set; } = "Aberto";
}