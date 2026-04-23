namespace HabitFlow.API.DTOs.Habits;

public class UpdateHabitDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Frequency { get; set; } = "Daily";
    public bool IsActive { get; set; } = true;
}