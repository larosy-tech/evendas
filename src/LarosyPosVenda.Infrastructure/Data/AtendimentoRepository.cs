using LarosyPosVenda.Domain.Entities;
using LarosyPosVenda.Domain.Interfaces;
using LarosyPosVenda.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LarosyPosVenda.Infrastructure.Repositories;

// Implementa a interface definida no Domain
public class AtendimentoRepository : IAtendimentoRepository
{
    private readonly AppDbContext _context;

    public AtendimentoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Atendimento>> GetAllAsync()
        => await _context.Atendimentos.AsNoTracking().ToListAsync();

    public async Task<Atendimento?> GetByIdAsync(int id)
        => await _context.Atendimentos.FindAsync(id);

    public async Task<Atendimento> CreateAsync(Atendimento atendimento)
    {
        _context.Atendimentos.Add(atendimento);
        await _context.SaveChangesAsync();
        return atendimento;
    }

    public async Task<Atendimento?> UpdateAsync(Atendimento atendimento)
    {
        _context.Atendimentos.Update(atendimento);
        await _context.SaveChangesAsync();
        return atendimento;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var atendimento = await _context.Atendimentos.FindAsync(id);
        if (atendimento is null) return false;

        _context.Atendimentos.Remove(atendimento);
        await _context.SaveChangesAsync();
        return true;
    }
}