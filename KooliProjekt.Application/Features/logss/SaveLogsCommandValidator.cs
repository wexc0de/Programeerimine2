using FluentValidation;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.logss
{
	public class SaveLogsCommandValidator : AbstractValidator<SaveLogsCommand>
	{
		public SaveLogsCommandValidator(ApplicationDbContext dbContext)
		{
			RuleFor(x => x.Id)
				.GreaterThanOrEqualTo(0)
				.WithMessage("Id must be greater than or equal to 0.");

			RuleFor(x => x.date)
				.NotEmpty()
				.WithMessage("Date is required.");

			RuleFor(x => x.hours)
				.GreaterThan(0)
				.WithMessage("Hours must be greater than 0.")
				.LessThanOrEqualTo(24)
				.WithMessage("Hours cannot exceed 24.");

			RuleFor(x => x.worker)
				.NotEmpty()
				.WithMessage("Worker is required.")
				.MaximumLength(100)
				.WithMessage("Worker cannot exceed 100 characters.");

			RuleFor(x => x.description)
				.NotEmpty()
				.WithMessage("Description is required.")
				.MaximumLength(500)
				.WithMessage("Description cannot exceed 500 characters.");
		}
	}
}