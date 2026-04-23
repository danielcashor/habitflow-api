using HabitFlow.API.Data;
using HabitFlow.API.Models;
using HabitFlow.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HabitFlow.API.Repositories;

public class HabitLogRepository : IHabitLogRepository
{
    private readonly AppDbContext _context;

    public HabitLogRepository(AppDbContext context) => _context = context;

    public async Task<HabitLog> CreateAsync(HabitLog log)
    {
        _context.HabitLogs.Add(log);
        await _context.SaveChangesAsync();
        return log;
    }

    public async Task<IEnumerable<HabitLog>> GetByHabitIdAsync(int habitId)
        => await _context.HabitLogs
            .Where(l => l.HabitId == habitId)
            .OrderByDescending(l => l.CompletedAt)
            .ToListAsync();
}