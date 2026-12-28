using Backend_Todo.Common.Enums;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend_Todo.Application.Managements.AccountManagement.Commands.AuthenticateUser
{
    public class AuthenticateUserValidator : AbstractValidator<AuthenticateUserCommand>
    {
        public AuthenticateUserValidator()
        {
            RuleFor(x => x.EmailId).NotEmpty().WithMessage(FluentValidatorMessages.EmailRequired.ToString())
                .EmailAddress().WithMessage(FluentValidatorMessages.EmailInvalid.ToString());

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage(FluentValidatorMessages.PasswordRequired.ToString());
        }
    }
}
