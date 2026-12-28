using Backend_Todo.Domain.Models.Account;
using Backend_Todo.Domain.Models.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend_Todo.Application.Managements.AccountManagement.Commands.AuthenticateUser
{
    public class AuthenticateUserCommand : IRequest<ResponseModel<UserAuthResult>>
    {
        public string EmailId { get; set; }
        public string Password { get; set; }
    }
}
