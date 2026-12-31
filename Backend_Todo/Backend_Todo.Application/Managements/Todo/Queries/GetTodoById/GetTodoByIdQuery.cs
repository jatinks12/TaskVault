using Backend_Todo.Domain.Models.Common;
using Backend_Todo.Domain.Models.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend_Todo.Application.Managements.Todo.Queries.GetTodoById
{
    public class GetTodoByIdQuery: IRequest<ResponseModel<TodoList>>
    {
        public long Id { get; set; }
    }
}
