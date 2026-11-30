using FluentValidation;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.logss
{
	public class DeleteLogsCommandValidator : AbstractValidator<DeleteLogsCommand>
	{
		public DeleteLogsCommandValidator(ApplicationDbContext dbContext)
		{
			RuleFor(x => x.Id)
				.GreaterThan(0)
				.WithMessage("Id must be greater than 0.");
		}
	}
}