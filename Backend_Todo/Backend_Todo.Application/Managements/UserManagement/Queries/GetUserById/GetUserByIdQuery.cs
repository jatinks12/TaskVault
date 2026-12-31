using Backend_Todo.Domain.Entities.User;
using Backend_Todo.Domain.Models.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend_Todo.Application.Managements.UserManagement.Queries.GetUserById
{
    public class GetUserByIdQuery : IRequest<ResponseModel<UserResponse>>
    {
        public long Id { get; set; }
    }
}
