using FluentValidation;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.users
{
	public class SaveUsersCommandValidator : AbstractValidator<SaveUsersCommand>
	{
		public SaveUsersCommandValidator(ApplicationDbContext dbContext)
		{
			RuleFor(x => x.Id)
				.GreaterThanOrEqualTo(0)
				.WithMessage("Id must be greater than or equal to 0.");

			RuleFor(x => x.name)
				.NotEmpty()
				.WithMessage("Name is required.")
				.MaximumLength(100)
				.WithMessage("Name cannot exceed 100 characters.");

			RuleFor(x => x.password)
				.NotEmpty()
				.WithMessage("Password is required.")
				.MinimumLength(6)
				.WithMessage("Password must be at least 6 characters.");

			RuleFor(x => x.email)
				.NotEmpty()
				.WithMessage("Email is required.")
				.EmailAddress()
				.WithMessage("Email is not valid.");
		}
	}
}