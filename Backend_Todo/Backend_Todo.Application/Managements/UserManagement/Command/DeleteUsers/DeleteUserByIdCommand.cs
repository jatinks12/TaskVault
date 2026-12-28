using Backend_Todo.Domain.Models.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend_Todo.Application.Managements.UserManagement.Command.DeleteUsers
{
    public class DeleteUserByIdCommand : IRequest<ResponseModel>
    {
        public long Id { get; set; }
    }
}
