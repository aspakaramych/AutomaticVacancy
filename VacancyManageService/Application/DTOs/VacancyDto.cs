namespace VacancyManageService.Application.DTOs;

public record VacancyDto(Guid Id, string Title, string Description, string Location, string Status);