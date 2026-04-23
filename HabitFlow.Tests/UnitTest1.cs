using FluentAssertions;
using HabitFlow.API.DTOs.Habits;
using HabitFlow.API.Models;
using HabitFlow.API.Repositories.Interfaces;
using HabitFlow.API.Services;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Moq;

namespace HabitFlow.Tests;

public class HabitServiceTests
{
    private readonly Mock<IHabitRepository> _repoMock;
    private readonly Mock<IMemoryCache> _cacheMock;
    private readonly Mock<ILogger<HabitService>> _loggerMock;
    private readonly HabitService _service;

    public HabitServiceTests()
    {
        _repoMock   = new Mock<IHabitRepository>();
        _cacheMock  = new Mock<IMemoryCache>();
        _loggerMock = new Mock<ILogger<HabitService>>();

        object? cacheVal = null;
        _cacheMock.Setup(c => c.TryGetValue(It.IsAny<object>(), out cacheVal)).Returns(false);
        _cacheMock.Setup(c => c.CreateEntry(It.IsAny<object>()))
                  .Returns(Mock.Of<ICacheEntry>());

        _service = new HabitService(_repoMock.Object, _cacheMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task CreateHabit_ShouldReturnDto_WhenValidData()
    {
        var dto   = new CreateHabitDto { Name = "Meditar", Frequency = "Daily" };
        var habit = new Habit { Id = 1, Name = "Meditar", Frequency = "Daily", UserId = 1, Logs = new List<HabitLog>() };

        _repoMock.Setup(r => r.CreateAsync(It.IsAny<Habit>())).ReturnsAsync(habit);

        var result = await _service.CreateHabitAsync(1, dto);

        result.Should().NotBeNull();
        result.Name.Should().Be("Meditar");
        result.Id.Should().Be(1);
        _repoMock.Verify(r => r.CreateAsync(It.IsAny<Habit>()), Times.Once);
    }

    [Fact]
    public async Task GetHabitById_ShouldReturnNull_WhenHabitDoesNotBelongToUser()
    {
        var habit = new Habit { Id = 1, UserId = 99, Logs = new List<HabitLog>() };
        _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(habit);

        var result = await _service.GetHabitByIdAsync(1, userId: 1);

        result.Should().BeNull();
    }

    [Fact]
    public async Task DeleteHabit_ShouldReturnFalse_WhenHabitDoesNotBelongToUser()
    {
        var habit = new Habit { Id = 1, UserId = 99, Logs = new List<HabitLog>() };
        _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(habit);

        var result = await _service.DeleteHabitAsync(1, userId: 1);

        result.Should().BeFalse();
    }

    [Fact]
    public async Task GetHabits_ShouldReturnPagedResult()
    {
        var habits = new List<Habit>
        {
            new() { Id = 1, Name = "Ejercicio", Frequency = "Daily", UserId = 1, Logs = new List<HabitLog>() },
            new() { Id = 2, Name = "Leer",      Frequency = "Daily", UserId = 1, Logs = new List<HabitLog>() }
        };

        _repoMock.Setup(r => r.GetByUserIdAsync(1, null, null, "createdAt", false, 1, 10))
                 .ReturnsAsync(habits);
        _repoMock.Setup(r => r.CountByUserIdAsync(1, null, null))
                 .ReturnsAsync(2);

        var result = await _service.GetHabitsAsync(1, null, null, "createdAt", false, 1, 10);

        result.Items.Should().HaveCount(2);
        result.TotalCount.Should().Be(2);
        result.TotalPages.Should().Be(1);
    }
}