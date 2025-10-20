using VacancyManageService.Application.Commands;
using VacancyManageService.Application.Interfaces;
using VacancyManageService.Domain.Entities;

namespace VacancyManageService.Application.Handlers;

public class CreateVacancyCommandHandler
{
    private readonly IVacancyRepository _repository;

    public CreateVacancyCommandHandler(IVacancyRepository repository)
    {
        _repository = repository;
    }

    public async Task<Guid> Handle(CreateVacancyCommand command)
    {
        var vacancy = new Vacancy
        {
            Id = Guid.NewGuid(),
            Title = command.Title,
            Description = command.Description,
            Location = command.Location,
            HiringManagerId = command.HiringManagerId,
            Status = VacancyStatus.Draft
        };
        await _repository.AddAsync(vacancy);
        return vacancy.Id;
    }
}