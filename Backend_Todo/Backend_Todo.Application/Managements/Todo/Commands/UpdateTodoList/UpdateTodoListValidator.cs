using Backend_Todo.Common.Enums;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend_Todo.Application.Managements.Todo.Commands.UpdateTodoList
{
    public class UpdateTodoListValidator: AbstractValidator<UpdateTodoListCommand>
    {
        public UpdateTodoListValidator()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage(FluentValidatorMessages.IdRequired.ToString());
            RuleFor(x => x.Title).NotEmpty().WithMessage(FluentValidatorMessages.TitleRequired.ToString());
            RuleFor(x => x.Title).NotNull().WithMessage(FluentValidatorMessages.TitleRequired.ToString());
        }
    }
}
