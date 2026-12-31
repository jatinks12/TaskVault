using Backend_Todo.Domain.Models.Common;
using Backend_Todo.Domain.Models;
using Backend_Todo.Domain.Models.Entities;
using Backend_Todo.Persistence;
using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;
using Backend_Todo.Application.Interfaces;

namespace Backend_Todo.Application.Managements.Todo.Queries.GetAllTodoList
{
    public class GetAllTodoListHandler : IRequestHandler<GetAllTodoListQuery,ResponseModel<List<TodoList>>>
    {
        private readonly ITodoRepository _todoRepository;
        private readonly IUserManagerService _userManager;

       public GetAllTodoListHandler(ITodoRepository todoRepository , IUserManagerService userManager)
        {
            _todoRepository = todoRepository;
            _userManager = userManager;
        }

        public async Task<ResponseModel<List<TodoList>>> Handle(GetAllTodoListQuery request , CancellationToken cancellationToken)
        {
            long loggedInUserId = _userManager.GetUserId();
            var result = await _todoRepository.GetAllTodoListQueryAsync(loggedInUserId);
            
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
