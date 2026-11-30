using FluentValidation;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.projects
{
	public class GetProjectQueryValidator : AbstractValidator<GetProjectQuery>
	{
		public GetProjectQueryValidator(ApplicationDbContext dbContext)
		{
			RuleFor(x => x.Id)
				.GreaterThan(0)
				.WithMessage("Id must be greater than 0.");
		}
	}
}