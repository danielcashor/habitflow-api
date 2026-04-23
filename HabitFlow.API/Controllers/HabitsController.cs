using HabitFlow.API.DTOs.Habits;
using HabitFlow.API.Models;
using HabitFlow.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
namespace HabitFlow.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class HabitsController : ControllerBase
{
    private readonly IHabitService _habitService;

    public HabitsController(IHabitService habitService) => _habitService = habitService;

    private int GetUserId() =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<HabitResponseDto>), 200)]
    public async Task<IActionResult> GetHabits(
        [FromQuery] string? frequency,
        [FromQuery] bool? isActive,
        [FromQuery] string sortBy    = "createdAt",
        [FromQuery] bool ascending   = false,
        [FromQuery] int page         = 1,
        [FromQuery] int pageSize     = 10)
    {
        var result = await _habitService.GetHabitsAsync(
            GetUserId(), frequency, isActive, sortBy, ascending, page, pageSize);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetHabit(int id)
    {
        var habit = await _habitService.GetHabitByIdAsync(id, GetUserId());
        return habit is null ? NotFound() : Ok(habit);
    }

    [HttpPost]
    public async Task<IActionResult> CreateHabit([FromBody] CreateHabitDto dto)
    {
        var created = await _habitService.CreateHabitAsync(GetUserId(), dto);
        return CreatedAtAction(nameof(GetHabit), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateHabit(int id, [FromBody] UpdateHabitDto dto)
    {
        var updated = await _habitService.UpdateHabitAsync(id, GetUserId(), dto);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteHabit(int id)
    {
        var deleted = await _habitService.DeleteHabitAsync(id, GetUserId());
        return deleted ? NoContent() : NotFound();
    }
}