using FluentValidation;
using HabitFlow.API.DTOs.Habits;
namespace HabitFlow.API.Validators;

public class CreateHabitValidator : AbstractValidator<CreateHabitDto>
{
    public CreateHabitValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre es requerido")
            .MaximumLength(100).WithMessage("Máximo 100 caracteres");

        RuleFor(x => x.Frequency)
            .Must(f => f is "Daily" or "Weekly")
            .WithMessage("La frecuencia debe ser 'Daily' o 'Weekly'");
    }
}