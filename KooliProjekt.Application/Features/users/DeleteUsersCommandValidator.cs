using FluentValidation;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.users
{
	public class DeleteUsersCommandValidator : AbstractValidator<DeleteUsersCommand>
	{
		public DeleteUsersCommandValidator(ApplicationDbContext dbContext)
		{
			RuleFor(x => x.Id)
				.GreaterThan(0)
				.WithMessage("Id must be greater than 0.");
		}
	}
}