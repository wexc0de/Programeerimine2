using FluentValidation;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.logs
{
	public class GetLogQueryValidator : AbstractValidator<GetLogQuery>
	{
		public GetLogQueryValidator(ApplicationDbContext dbContext)
		{
			RuleFor(x => x.Id)
				.GreaterThan(0)
				.WithMessage("Id must be greater than 0.");
		}
	}
}