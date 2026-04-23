using HabitFlow.API.DTOs.HabitLogs;
using HabitFlow.API.Models;
using HabitFlow.API.Repositories.Interfaces;
using HabitFlow.API.Services.Interfaces;

namespace HabitFlow.API.Services;

public class HabitLogService : IHabitLogService
{
    private readonly IHabitLogRepository _logRepo;
    private readonly IHabitRepository _habitRepo;

    public HabitLogService(IHabitLogRepository logRepo, IHabitRepository habitRepo)
    {
        _logRepo   = logRepo;
        _habitRepo = habitRepo;
    }

    public async Task<HabitLogResponseDto> CreateLogAsync(int habitId, int userId, CreateHabitLogDto dto)
    {
        var habit = await _habitRepo.GetByIdAsync(habitId)
            ?? throw new InvalidOperationException("Hábito no encontrado");

        if (habit.UserId != userId)
            throw new UnauthorizedAccessException("No tienes permiso para registrar este hábito");

        var log = new HabitLog
        {
            HabitId     = habitId,
            CompletedAt = DateTime.UtcNow,
            Notes       = dto.Notes
        };

        var created = await _logRepo.CreateAsync(log);
        return MapToDto(created);
    }

    public async Task<IEnumerable<HabitLogResponseDto>> GetLogsByHabitAsync(int habitId, int userId)
    {
        var habit = await _habitRepo.GetByIdAsync(habitId)
            ?? throw new InvalidOperationException("Hábito no encontrado");

        if (habit.UserId != userId)
            throw new UnauthorizedAccessException("No tienes permiso para ver este hábito");

        var logs = await _logRepo.GetByHabitIdAsync(habitId);
        return logs.Select(MapToDto);
    }

    private static HabitLogResponseDto MapToDto(HabitLog log) => new()
    {
        Id          = log.Id,
        HabitId     = log.HabitId,
        CompletedAt = log.CompletedAt,
        Notes       = log.Notes
    };
}