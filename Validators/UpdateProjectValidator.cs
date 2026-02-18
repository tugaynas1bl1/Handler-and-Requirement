using Handler_and_Requirement_for_TaskStatus.DTOs;
using FluentValidation;

namespace Handler_and_Requirement_for_TaskStatus.Validators;

public class UpdateProjectValidator : AbstractValidator<UpdateProjectDto>
{
    public UpdateProjectValidator()
    {
        RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Project Name is required")
                .MinimumLength(3).WithMessage("Project name must be at least 3 characters long");
    }
}
