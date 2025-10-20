using VacancyManageService.Domain.Entities;

namespace VacancyManageService.Application.Interfaces;

public interface IVacancyRepository
{
    Task<Vacancy?> GetByIdAsync(Guid id);
    Task AddAsync(Vacancy vacancy);
    Task UpdateAsync(Vacancy vacancy);
    Task<IEnumerable<Vacancy>> GetActiveVacanciesAsync();
}