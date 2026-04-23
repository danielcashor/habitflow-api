namespace HabitFlow.API.DTOs.Habits;

public class HabitResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Frequency { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public int TotalCompletions { get; set; }
    public DateTime CreatedAt { get; set; }
}