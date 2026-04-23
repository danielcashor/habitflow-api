using HabitFlow.API.Models;

namespace HabitFlow.API.Repositories.Interfaces;

public interface IHabitRepository
{
    Task<IEnumerable<Habit>> GetByUserIdAsync(int userId, string? frequency, bool? isActive, string sortBy, bool ascending, int page, int pageSize);
    Task<Habit?> GetByIdAsync(int id);
    Task<Habit> CreateAsync(Habit habit);
    Task UpdateAsync(Habit habit);
    Task DeleteAsync(Habit habit);
    Task<int> CountByUserIdAsync(int userId, string? frequency, bool? isActive);
}