using FluentValidation;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.projects
{
	public class DeleteProjectsCommandValidator : AbstractValidator<DeleteProjectsCommand>
	{
		public DeleteProjectsCommandValidator(ApplicationDbContext dbContext)
		{
			RuleFor(x => x.Id)
				.GreaterThan(0)
				.WithMessage("Id must be greater than 0.");
		}
	}
}