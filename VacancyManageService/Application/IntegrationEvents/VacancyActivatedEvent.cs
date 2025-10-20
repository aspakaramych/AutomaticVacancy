namespace VacancyManageService.Application.IntegrationEvents;

public record VacancyActivatedEvent(Guid VacancyId, string Title, string Location, Guid HiringManager);