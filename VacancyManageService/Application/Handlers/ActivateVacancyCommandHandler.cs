using VacancyManageService.Application.Commands;
using VacancyManageService.Application.DTOs;
using VacancyManageService.Application.IntegrationEvents;
using VacancyManageService.Application.Interfaces;
using VacancyManageService.Domain.Entities;

namespace VacancyManageService.Application.Handlers;

public class ActivateVacancyCommandHandler
{
    private readonly IVacancyRepository _repository;
    private readonly IMessageProducer _messageProducer;
    private readonly ICacheService _cacheService;

    public ActivateVacancyCommandHandler(IVacancyRepository repository, IMessageProducer messageProducer,
        ICacheService cacheService)
    {
        _repository = repository;
        _messageProducer = messageProducer;
        _cacheService = cacheService;
    }

    public async Task Handle(ActivateVacancyCommand command)
    {
        var vacancy = await _repository.GetByIdAsync(command.VacancyId) ??
                      throw new KeyNotFoundException($"Vacancy not found: {command.VacancyId}");

        vacancy.Status = VacancyStatus.Active;
        vacancy.ClosingDate = null;
        await _repository.UpdateAsync(vacancy);

        var vacancyEvent = new VacancyActivatedEvent
        (
            vacancy.Id,
            vacancy.Title,
            vacancy.Location,
            vacancy.HiringManagerId
        );
        
        await _messageProducer.PublishAsync("vacancy_exchange", "vacancy.activated", vacancyEvent);
        var cacheDto = new VacancyDto(vacancy.Id, vacancy.Title, vacancy.Description, vacancy.Location,
            vacancy.Status.ToString());
        await _cacheService.SetAsync($"vacancy:{vacancy.Id}", cacheDto, TimeSpan.FromHours(1));
    }
}