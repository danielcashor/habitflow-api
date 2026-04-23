using HabitFlow.API.DTOs.HabitLogs;
using HabitFlow.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HabitFlow.API.Controllers;

[ApiController]
[Route("api/habits/{habitId}/logs")]
[Authorize]
public class HabitLogsController : ControllerBase
{
    private readonly IHabitLogService _habitLogService;

    public HabitLogsController(IHabitLogService habitLogService) => _habitLogService = habitLogService;

    private int GetUserId() =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> GetLogs(int habitId)
    {
        var logs = await _habitLogService.GetLogsByHabitAsync(habitId, GetUserId());
        return Ok(logs);
    }

    [HttpPost]
    public async Task<IActionResult> CreateLog(int habitId, [FromBody] CreateHabitLogDto dto)
    {
        var log = await _habitLogService.CreateLogAsync(habitId, GetUserId(), dto);
        return CreatedAtAction(nameof(GetLogs), new { habitId }, log);
    }
}