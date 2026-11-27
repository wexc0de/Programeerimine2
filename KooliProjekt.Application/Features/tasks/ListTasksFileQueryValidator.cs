using System;
using System.Collections.Generic;
using System.Text;
using FluentValidation;

namespace KooliProjekt.Application.Features.tasks
{
    public class ListTasksFileQueryValidator : AbstractValidator<ListTasksFileQuery>
    {
        public ListTasksFileQueryValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThanOrEqualTo(1).WithMessage("Id must be greater than or equal to 1.");
        }
    }
}