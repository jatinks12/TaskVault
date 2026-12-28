using MediatR;
using Backend_Todo.Domain.Models.Common;

namespace Backend_Todo.Application.Managements.Todo.Commands.AddTodoList
{
    public class AddTodoListCommand : IRequest<ResponseModel>
    {
        public String Title { get; set; }
        public String Description { get; set; }
    }
}
