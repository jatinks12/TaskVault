using Backend_Todo.Domain.Enums;
using Backend_Todo.Domain.Models.Common;
using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend_Todo.Application.Managements.UserManagement.Command.UpdateUsers
{
    public class UpdateUserCommand : IRequest<ResponseModel>
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public UserType UserType { get; set; }
    }
}
