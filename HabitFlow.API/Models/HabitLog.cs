namespace HabitFlow.API.Models;

public class HabitLog
{
    public int Id { get; set; }
    public DateTime CompletedAt { get; set; } = DateTime.UtcNow;
    public string? Notes { get; set; }

    public int HabitId { get; set; }
    public Habit Habit { get; set; } = null!;
}