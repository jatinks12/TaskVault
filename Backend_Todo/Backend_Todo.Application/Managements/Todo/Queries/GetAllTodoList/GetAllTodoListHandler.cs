using Backend_Todo.Domain.Models.Common;
using Backend_Todo.Domain.Models;
using Backend_Todo.Domain.Models.Entities;
using Backend_Todo.Persistence;
using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend_Todo.Application.Managements.Todo.Queries.GetAllTodoList
{
    public class GetAllTodoListHandler : IRequestHandler<GetAllTodoListQuery,ResponseModel<List<TodoList>>>
    {
        private readonly ITodoRepository _todoRepository;

       public GetAllTodoListHandler(ITodoRepository todoRepository)
        {
            _todoRepository = todoRepository;
        }

        public async Task<ResponseModel<List<TodoList>>> Handle(GetAllTodoListQuery request , CancellationToken cancellationToken)
        {
            var result = await _todoRepository.GetAllTodoListQueryAsync();
            return new ResponseModel<List<TodoList>>()
            {
                Error = false,
                StatusCode = StatusCodes.Status200OK,
                MessageId = "Success",
                MessageText = "Todo List fetched successfully",
                Data = result
            };
        }
    }
}
