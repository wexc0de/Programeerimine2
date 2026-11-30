using FluentValidation;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.users
{
	public class ListUsersQueryValidator : AbstractValidator<ListUsersQuery>
	{
		public ListUsersQueryValidator(ApplicationDbContext dbContext)
		{
			RuleFor(x => x.Page)
				.GreaterThan(0)
				.WithMessage("Page must be greater than 0.");

			RuleFor(x => x.PageSize)
				.InclusiveBetween(1, 100)
				.WithMessage("PageSize must be between 1 and 100.");
		}
	}
}