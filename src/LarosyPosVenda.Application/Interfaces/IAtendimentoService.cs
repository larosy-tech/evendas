using LarosyPosVenda.Application.DTOs;

namespace LarosyPosVenda.Application.Interfaces;

public interface IAtendimentoService
{
    Task<IEnumerable<AtendimentoResponseDto>> GetAllAsync();
    Task<AtendimentoResponseDto?> GetByIdAsync(int id);
    Task<AtendimentoResponseDto> CreateAsync(AtendimentoRequestDto dto);
    Task<AtendimentoResponseDto?> UpdateAsync(int id, AtendimentoRequestDto dto);
    Task<bool> DeleteAsync(int id);
}