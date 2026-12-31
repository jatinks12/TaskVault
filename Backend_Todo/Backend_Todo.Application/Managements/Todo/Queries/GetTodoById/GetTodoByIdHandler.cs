using Backend_Todo.Application.Interfaces;
using Backend_Todo.Common.Enums;
using Backend_Todo.Common.Utility;
using Backend_Todo.Domain.Models.Common;
using Backend_Todo.Domain.Models.Entities;
using Backend_Todo.Persistence;
using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend_Todo.Application.Managements.Todo.Queries.GetTodoById
{
    public class GetTodoByIdHandler : IRequestHandler<GetTodoByIdQuery ,  ResponseModel<TodoList>>
    {
        private readonly ITodoRepository _todoRepository;
        private readonly IUserManagerService _userManager; 
        public GetTodoByIdHandler(ITodoRepository todoRepository , IUserManagerService userManager)
        {
            _todoRepository = todoRepository;
            _userManager = userManager;
        } 
        public async Task<ResponseModel<TodoList>> Handle(GetTodoByIdQuery request , CancellationToken cancellation)
        {
            long loggedInUserId = _userManager.GetUserId();
            TodoList todolist = await _todoRepository.GetTodoByIdQueryAsync(request.Id, loggedInUserId);
            return new ResponseModel<TodoList>()
            {
                Error = false,
                StatusCode = StatusCodes.Status200OK,
                MessageId = SuccessMessages.FetchSuccess.ToString(),
                MessageText = SuccessMessages.FetchSuccess.GetEnumDescription().ToString(),
                Data = todolist,
            };
        }
    }
}
