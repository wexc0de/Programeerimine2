using FluentValidation;

namespace KooliProjekt.Application.Features.projects
{
    public class ListProjectsQueryValidator : AbstractValidator<ListProjectsQuery>
    {
        public ListProjectsQueryValidator()
        {
            RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
            RuleFor(x => x.PageSize).GreaterThanOrEqualTo(1);
        }
    }
}
