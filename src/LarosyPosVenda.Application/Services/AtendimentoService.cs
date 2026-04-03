using LarosyPosVenda.Application.DTOs;
using LarosyPosVenda.Application.Interfaces;
using LarosyPosVenda.Domain.Entities;
using LarosyPosVenda.Domain.Interfaces;

namespace LarosyPosVenda.Application.Services;

public class AtendimentoService : IAtendimentoService
{
    // Depende da INTERFACE do Domain, nunca da implementação concreta
    private readonly IAtendimentoRepository _repository;

    public AtendimentoService(IAtendimentoRepository repository)
    {
        _repository = repository;
    }

    private static AtendimentoResponseDto ToResponse(Atendimento a) => new()
    {
        Id = a.Id,
        ClienteNome = a.ClienteNome,
        Descricao = a.Descricao,
        Status = a.Status,
        DataAbertura = a.DataAbertura,
        DataEncerramento = a.DataEncerramento
    };

    public async Task<IEnumerable<AtendimentoResponseDto>> GetAllAsync()
    {
        var lista = await _repository.GetAllAsync();
        return lista.Select(ToResponse);
    }

    public async Task<AtendimentoResponseDto?> GetByIdAsync(int id)
    {
        var atendimento = await _repository.GetByIdAsync(id);
        return atendimento is null ? null : ToResponse(atendimento);
    }

    public async Task<AtendimentoResponseDto> CreateAsync(AtendimentoRequestDto dto)
    {
        // Usa o factory method da entidade, que contém as regras de criação
        var atendimento = Atendimento.Criar(dto.ClienteNome, dto.Descricao, dto.Status);
        var criado = await _repository.CreateAsync(atendimento);
        return ToResponse(criado);
    }

    public async Task<AtendimentoResponseDto?> UpdateAsync(int id, AtendimentoRequestDto dto)
    {
        var atendimento = await _repository.GetByIdAsync(id);
        if (atendimento is null) return null;

        // Chama o comportamento da entidade, não seta propriedades diretamente
        atendimento.Atualizar(dto.ClienteNome, dto.Descricao, dto.Status);
        var atualizado = await _repository.UpdateAsync(atendimento);
        return atualizado is null ? null : ToResponse(atualizado);
    }

    public Task<bool> DeleteAsync(int id)
        => _repository.DeleteAsync(id);
}