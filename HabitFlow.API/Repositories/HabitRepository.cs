using HabitFlow.API.Data;
using HabitFlow.API.Models;
using HabitFlow.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HabitFlow.API.Repositories;

public class HabitRepository : IHabitRepository
{
    private readonly AppDbContext _context;

    public HabitRepository(AppDbContext context) => _context = context;

    public async Task<IEnumerable<Habit>> GetByUserIdAsync(
        int userId, string? frequency, bool? isActive,
        string sortBy, bool ascending, int page, int pageSize)
    {
        var query = _context.Habits
            .Include(h => h.Logs)
            .Where(h => h.UserId == userId);

        if (!string.IsNullOrEmpty(frequency))
            query = query.Where(h => h.Frequency == frequency);

        if (isActive.HasValue)
            query = query.Where(h => h.IsActive == isActive.Value);

        query = sortBy.ToLower() switch
        {
            "name"      => ascending ? query.OrderBy(h => h.Name) : query.OrderByDescending(h => h.Name),
            "createdat" => ascending ? query.OrderBy(h => h.CreatedAt) : query.OrderByDescending(h => h.CreatedAt),
            _           => query.OrderByDescending(h => h.CreatedAt)
        };

        return await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<Habit?> GetByIdAsync(int id)
        => await _context.Habits.Include(h => h.Logs).FirstOrDefaultAsync(h => h.Id == id);

    public async Task<Habit> CreateAsync(Habit habit)
    {
        _context.Habits.Add(habit);
        await _context.SaveChangesAsync();
        return habit;
    }

    public async Task UpdateAsync(Habit habit)
    {
        _context.Habits.Update(habit);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Habit habit)
    {
        _context.Habits.Remove(habit);
        await _context.SaveChangesAsync();
    }

    public async Task<int> CountByUserIdAsync(int userId, string? frequency, bool? isActive)
    {
        var query = _context.Habits.Where(h => h.UserId == userId);
        if (!string.IsNullOrEmpty(frequency)) query = query.Where(h => h.Frequency == frequency);
        if (isActive.HasValue) query = query.Where(h => h.IsActive == isActive.Value);
        return await query.CountAsync();
    }
}