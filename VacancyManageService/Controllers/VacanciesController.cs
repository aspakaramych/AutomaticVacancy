using Microsoft.AspNetCore.Mvc;
using VacancyManageService.Application.Commands;
using VacancyManageService.Application.DTOs;
using VacancyManageService.Application.Handlers;
using VacancyManageService.Application.Interfaces;
using VacancyManageService.Application.Queries;

namespace VacancyManageService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VacanciesController : ControllerBase
{
    private readonly CreateVacancyCommandHandler _createHandler;
    private readonly ActivateVacancyCommandHandler _activateHandler;
    private readonly GetVacancyQueryHandler _getVacancyQueryHandler;
    private readonly ICacheService _cacheService;

    public VacanciesController(CreateVacancyCommandHandler createHandler, ActivateVacancyCommandHandler activateHandler,
        GetVacancyQueryHandler getVacancyQueryHandler, ICacheService cacheService)
    {
        _createHandler = createHandler;
        _activateHandler = activateHandler;
        _getVacancyQueryHandler = getVacancyQueryHandler;
        _cacheService = cacheService;
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateAsync([FromBody] CreateVacancyCommand command)
    {
        var vacancyId = await _createHandler.Handle(command);
        return CreatedAtAction(nameof(GetVacancy), new { vacancyId = vacancyId }, command);
    }
    
    [HttpPut("{id:guid}/activate")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ActivateAsync(Guid id)
    {
        try
        {
            await _activateHandler.Handle(new ActivateVacancyCommand(id));
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetVacancy(Guid id)
    {
        var cachedVacancy = await _cacheService.GetAsync<VacancyDto>($"vacancy:{id}");
        if (cachedVacancy != null)
        {
            return Ok(cachedVacancy);
        }

        var vacancy = await _getVacancyQueryHandler.Handle(new GetVacancyQuery(id));

        if (vacancy == null)
        {
            return NotFound();
        }

        if (vacancy.Status == "Active")
        {
            await _cacheService.SetAsync($"vacancy:{id}", vacancy, TimeSpan.FromMinutes(30));
        }
        return Ok(vacancy);
    }
}