using Microsoft.EntityFrameworkCore;
using VacancyManageService.Application.Interfaces;
using VacancyManageService.Domain.Entities;

namespace VacancyManageService.Infrastructure.Persistence;

public class VacancyRepository : IVacancyRepository
{
    private readonly VacancyDbContext _context;

    public VacancyRepository(VacancyDbContext context)
    {
        _context = context;
    }
    
    public async Task<Vacancy?> GetByIdAsync(Guid id)
    {
        return await _context.Vacancies.FindAsync(id);
    }

    public async Task AddAsync(Vacancy vacancy)
    {
        await _context.Vacancies.AddAsync(vacancy);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Vacancy vacancy)
    {
        _context.Vacancies.Update(vacancy);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<Vacancy>> GetActiveVacanciesAsync()
    {
        return await _context.Vacancies.Where(v => v.Status == VacancyStatus.Active).ToListAsync();
    }
}