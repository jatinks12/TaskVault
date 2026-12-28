using Backend_Todo.Domain.Models.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend_Todo.Application.Managements.Todo.Commands.DeleteTodoList
{
    public class DeleteTodoByIdCommand : IRequest<ResponseModel>
    {
        public long Id { get; set; }
    }
}
