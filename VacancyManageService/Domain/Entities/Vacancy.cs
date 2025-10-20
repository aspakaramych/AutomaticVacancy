using System.ComponentModel.DataAnnotations;

namespace VacancyManageService.Domain.Entities;

public class Vacancy
{
    public Guid Id { get; set; }
    
    [MaxLength(250)]
    public string Title { get; set; } = string.Empty;
    
    public string Description { get; set; } = string.Empty;
    
    [MaxLength(100)]
    public string Location { get; set; } = string.Empty;
    
    public VacancyStatus Status { get; set; } = VacancyStatus.Draft;
    
    public Guid HiringManagerId { get; set; }
    
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    
    public DateTime? ClosingDate { get; set; }
}

public enum VacancyStatus
{
    Draft = 0,
    Active = 1,
    Closed = 2,
    OnHold = 3
}