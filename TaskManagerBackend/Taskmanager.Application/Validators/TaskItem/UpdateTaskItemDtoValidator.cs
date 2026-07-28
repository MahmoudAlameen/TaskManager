using FluentValidation;
using TaskManager.Application.DTOs.TaskItems;

namespace TaskManager.Application.Validators.TaskItems;

public class UpdateTaskItemDtoValidator : AbstractValidator<UpdateTaskItemDto>
{
    public UpdateTaskItemDtoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(150);

        RuleFor(x => x.Description)
            .MaximumLength(1000);

        RuleFor(x => x.Status)
            .IsInEnum();

        RuleFor(x => x.ProjectId)
            .GreaterThan(0);
    }
}