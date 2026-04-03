namespace LarosyPosVenda.Application.DTOs;

public class AtendimentoResponseDto
{
    public int Id { get; set; }
    public string ClienteNome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime DataAbertura { get; set; }
    public DateTime? DataEncerramento { get; set; }
}
