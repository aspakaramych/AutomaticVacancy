using Microsoft.EntityFrameworkCore;
using VacancyManageService.Domain.Entities;

namespace VacancyManageService.Infrastructure.Persistence;

public class VacancyDbContext : DbContext
{
    public VacancyDbContext(DbContextOptions<VacancyDbContext> options) : base(options)
    {
        
    }
    
    public DbSet<Vacancy> Vacancies { get; set; } = null!;
}