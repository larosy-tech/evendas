using LarosyPosVenda.Domain.Entities;

namespace LarosyPosVenda.Domain.Interfaces;

// A interface fica no Domain, mas a implementação fica na Infrastructure
// Isso é o princípio da inversão de dependência (DIP) em ação
public interface IAtendimentoRepository
{
    Task<IEnumerable<Atendimento>> GetAllAsync();
    Task<Atendimento?> GetByIdAsync(int id);
    Task<Atendimento> CreateAsync(Atendimento atendimento);
    Task<Atendimento?> UpdateAsync(Atendimento atendimento);
    Task<bool> DeleteAsync(int id);
}
