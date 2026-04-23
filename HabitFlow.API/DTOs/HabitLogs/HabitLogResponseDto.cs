namespace HabitFlow.API.DTOs.HabitLogs;

public class HabitLogResponseDto
{
    public int Id { get; set; }
    public int HabitId { get; set; }
    public DateTime CompletedAt { get; set; }
    public string? Notes { get; set; }
}