using Backend_Todo.Domain.Models;
using Backend_Todo.Domain.Models.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend_Todo.Application.Managements.Todo.Queries.GetTodoList
{
    public class GetTodoListQuery:IRequest<ResponseModel<TodoListVM>>
    {
        public long currentPage { get; set; }
        public long pageSize { get; set; }
    }
}
