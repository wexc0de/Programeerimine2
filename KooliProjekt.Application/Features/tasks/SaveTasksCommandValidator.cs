
using FluentValidation;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.tasks
{
    public class SaveTaskCommandValidator : AbstractValidator<SaveTasksCommand>
    {
        public SaveTaskCommandValidator(ApplicationDbContext dbContext)
        {
            RuleFor(x => x.Id)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Id must be greater than or equal to 0.");

            RuleFor(x => x.title)
                .NotEmpty()
                .WithMessage("Title is required.")
                .MaximumLength(100)
                .WithMessage("Title cannot exceed 100 characters.");

            RuleFor(x => x.start)
                .NotEmpty()
                .WithMessage("Start date is required.");

            RuleFor(x => x.estimatedhours)
                .GreaterThan(0)
                .WithMessage("Estimated hours must be greater than 0.");

            RuleFor(x => x.responsiblePerson)
                .NotEmpty()
                .WithMessage("Responsible person is required.")
                .MaximumLength(100)
                .WithMessage("Responsible person cannot exceed 100 characters.");

            RuleFor(x => x.fixedprice)
                .NotEmpty()
                .WithMessage("Fixed price is required.");

            RuleFor(x => x.description)
                .NotEmpty()
                .WithMessage("Description is required.")
                .MaximumLength(500)
                .WithMessage("Description cannot exceed 500 characters.");

            RuleFor(x => x.IsCompleted)
                .NotNull()
                .WithMessage("IsCompleted is required.");

            RuleFor(x => x.FixedPrice)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Fixed price must be greater than or equal to 0.");
        }
    }
}
