using Backend_Todo.Domain.Models;
using Backend_Todo.Domain.Models.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend_Todo.Application.Managements.UserManagement.Queries.GetUsersList
{
    public class GetUsersListQuery : IRequest<ResponseModel<UserListVM>>
    {
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
    }
}
