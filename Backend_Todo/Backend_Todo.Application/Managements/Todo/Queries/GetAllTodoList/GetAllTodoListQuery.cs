using Backend_Todo.Domain.Models;
using Backend_Todo.Domain.Models.Entities;
using Backend_Todo.Domain.Models.Common;
using MediatR;

namespace Backend_Todo.Application.Managements.Todo.Queries.GetAllTodoList
{
    public class GetAllTodoListQuery : IRequest<ResponseModel<List<TodoList>>>
    {
    }
}
