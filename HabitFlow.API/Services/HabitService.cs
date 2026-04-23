using HabitFlow.API.DTOs.Habits;
using HabitFlow.API.Models;
using HabitFlow.API.Repositories.Interfaces;
using HabitFlow.API.Services.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace HabitFlow.API.Services;

public class HabitService : IHabitService
{
    private readonly IHabitRepository _habitRepo;
    private readonly IMemoryCache _cache;
    private readonly ILogger<HabitService> _logger;

    public HabitService(
        IHabitRepository habitRepo,
        IMemoryCache cache,
        ILogger<HabitService> logger)
    {
        _habitRepo = habitRepo;
        _cache = cache;
        _logger = logger;
    }

    public async Task<PagedResult<HabitResponseDto>> GetHabitsAsync(
        int userId,
        string? frequency,
        bool? isActive,
        string sortBy,
        bool ascending,
        int page,
        int pageSize)
    {
        var cacheKey = $"habits_{userId}_{frequency}_{isActive}_{sortBy}_{ascending}_{page}_{pageSize}";

        if (!_cache.TryGetValue(cacheKey, out PagedResult<HabitResponseDto>? cached))
        {
            _logger.LogInformation("Cache miss para hábitos del usuario {UserId}", userId);

            var habits = await _habitRepo.GetByUserIdAsync(
                userId, frequency, isActive, sortBy, ascending, page, pageSize);

            var total = await _habitRepo.CountByUserIdAsync(
                userId, frequency, isActive);

            cached = new PagedResult<HabitResponseDto>
            {
                Items = habits.Select(MapToDto).ToList(),
                TotalCount = total,
                Page = page,
                PageSize = pageSize
            };

            _cache.Set(cacheKey, cached, TimeSpan.FromMinutes(2));
        }

        return cached!;
    }

    public async Task<HabitResponseDto> CreateHabitAsync(int userId, CreateHabitDto dto)
    {
        var habit = new Habit
        {
            Name = dto.Name,
            Description = dto.Description,
            Frequency = dto.Frequency,
            UserId = userId
        };

        var created = await _habitRepo.CreateAsync(habit);

        _logger.LogInformation(
            "Hábito creado: {HabitId} para usuario {UserId}",
            created.Id,
            userId);

        return MapToDto(created);
    }

    public async Task<HabitResponseDto?> GetHabitByIdAsync(int id, int userId)
    {
        var habit = await _habitRepo.GetByIdAsync(id);

        if (habit is null || habit.UserId != userId)
            return null;

        return MapToDto(habit);
    }

    public async Task<HabitResponseDto?> UpdateHabitAsync(
        int id,
        int userId,
        UpdateHabitDto dto)
    {
        var habit = await _habitRepo.GetByIdAsync(id);

        if (habit is null || habit.UserId != userId)
            return null;

        habit.Name = dto.Name;
        habit.Description = dto.Description;
        habit.Frequency = dto.Frequency;
        habit.IsActive = dto.IsActive;

        await _habitRepo.UpdateAsync(habit);

        return MapToDto(habit);
    }

    public async Task<bool> DeleteHabitAsync(int id, int userId)
    {
        var habit = await _habitRepo.GetByIdAsync(id);

        if (habit is null || habit.UserId != userId)
            return false;

        await _habitRepo.DeleteAsync(habit);

        return true;
    }

    private static HabitResponseDto MapToDto(Habit h) => new()
    {
        Id = h.Id,
        Name = h.Name,
        Description = h.Description,
        Frequency = h.Frequency,
        IsActive = h.IsActive,
        TotalCompletions = h.Logs?.Count ?? 0,
        CreatedAt = h.CreatedAt
    };
}
