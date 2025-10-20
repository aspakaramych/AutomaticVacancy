namespace VacancyManageService.Application.Commands;

public record CreateVacancyCommand(string Title, string Description, string Location, Guid HiringManagerId);