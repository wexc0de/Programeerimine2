
using System;
using FluentValidation;

namespace KooliProjekt.Application.Features.projects
{
    public class SaveProjectsCommandValidator : AbstractValidator<SaveProjectsCommand>
    {
        public SaveProjectsCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Id must be greater than or equal to 0.");

            RuleFor(x => x.name)
                .NotEmpty()
                .WithMessage("Project name is required.")
                .MaximumLength(50)
                .WithMessage("Project name must not exceed 50 characters.");

            RuleFor(x => x.start)
                .NotEmpty()
                .WithMessage("Start date is required.");

            RuleFor(x => x.deadline)
                .NotEmpty()
                .WithMessage("Deadline is required.")
                .GreaterThanOrEqualTo(x => x.start)
                .WithMessage("Deadline must be after the start date.");

            RuleFor(x => x.budget)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Budget must be greater than or equal to 0.");
        }
    }
}
