using HabitFlow.API.DTOs.Habits;
using HabitFlow.API.Models;

namespace HabitFlow.API.Services.Interfaces;

public interface IHabitService
{
    Task<PagedResult<HabitResponseDto>> GetHabitsAsync(int userId, string? frequency, bool? isActive, string sortBy, bool ascending, int page, int pageSize);
    Task<HabitResponseDto?> GetHabitByIdAsync(int id, int userId);
    Task<HabitResponseDto> CreateHabitAsync(int userId, CreateHabitDto dto);
    Task<HabitResponseDto?> UpdateHabitAsync(int id, int userId, UpdateHabitDto dto);
    Task<bool> DeleteHabitAsync(int id, int userId);
}