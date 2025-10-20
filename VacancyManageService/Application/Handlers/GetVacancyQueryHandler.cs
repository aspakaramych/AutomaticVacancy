using VacancyManageService.Application.DTOs;
using VacancyManageService.Application.Interfaces;
using VacancyManageService.Application.Queries;
using VacancyManageService.Domain.Entities;

namespace VacancyManageService.Application.Handlers;

public class GetVacancyQueryHandler
{
    private readonly IVacancyRepository _vacancyRepository;
    private readonly ICacheService _cacheService;
    
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(30);
    private const string CacheKeyPrefix = "vacancy:";

    public GetVacancyQueryHandler(IVacancyRepository vacancyRepository, ICacheService cacheService)
    {
        _vacancyRepository = vacancyRepository;
        _cacheService = cacheService;
    }

    public async Task<VacancyDto?> Handle(GetVacancyQuery query)
    {
        var cacheKey = $"{CacheKeyPrefix}{query.Id}";
        var cachedVacancy = await _cacheService.GetAsync<VacancyDto>(cacheKey);
        if (cachedVacancy != null)
        {
            return cachedVacancy;
        }
        var vacancy = await _vacancyRepository.GetByIdAsync(query.Id);

        if (vacancy == null)
        {
            return null;
        }
        
        var resultDto = new VacancyDto(vacancy.Id, vacancy.Title, vacancy.Description, vacancy.Location, vacancy.Status.ToString());

        if (vacancy.Status == VacancyStatus.Active)
        {
            await _cacheService.SetAsync(cacheKey, resultDto, CacheDuration);
        }
        else
        {
            await _cacheService.RemoveAsync(cacheKey);
        }
        return resultDto;
    }
}