using FluentValidation;
using KooliProjekt.Application.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace KooliProjekt.Application.Features.tasks
{
    public class SaveTaskCommandValidator : AbstractValidator<SaveTaskCommand>
    {
        public SaveTaskCommandValidator(ApplicationDbContext dbContext)
        {
            RuleFor(x => x.Id)
                .GreaterThanOrEqualTo(1).WithMessage("Id must be greater than or equal to 1.");

            RuleFor(x => x.TaskId)
                .GreaterThanOrEqualTo(1).WithMessage("TaskId must be greater than or equal to 1.");

        }
    }
}