using Backend_Todo.Common.Enums;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend_Todo.Application.Managements.Todo.Commands.DeleteTodoList
{
    public class DeleteTodoByIdValidator : AbstractValidator<DeleteTodoByIdCommand>
    {
        public DeleteTodoByIdValidator()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage(FluentValidatorMessages.IdRequired.ToString());
            RuleFor(x => x.Id).NotNull().WithMessage(FluentValidatorMessages.IdRequired.ToString());
        }
    }
}
