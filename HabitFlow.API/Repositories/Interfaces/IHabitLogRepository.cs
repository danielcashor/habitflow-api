using HabitFlow.API.Models;

namespace HabitFlow.API.Repositories.Interfaces;

public interface IHabitLogRepository
{
    Task<HabitLog> CreateAsync(HabitLog log);
    Task<IEnumerable<HabitLog>> GetByHabitIdAsync(int habitId);
}