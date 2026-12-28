using Backend_Todo.Domain.Enums;
using Backend_Todo.Domain.Models.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace Backend_Todo.Application.Managements.UserManagement.Command.AddUsers
{
    public class AddUserCommand : IRequest<ResponseModel>
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public UserType UserType { get; set; } 
    }
}
