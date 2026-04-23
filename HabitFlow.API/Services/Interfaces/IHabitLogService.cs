using HabitFlow.API.DTOs.HabitLogs;

namespace HabitFlow.API.Services.Interfaces;

public interface IHabitLogService
{
    Task<HabitLogResponseDto> CreateLogAsync(int habitId, int userId, CreateHabitLogDto dto);
    Task<IEnumerable<HabitLogResponseDto>> GetLogsByHabitAsync(int habitId, int userId);
}