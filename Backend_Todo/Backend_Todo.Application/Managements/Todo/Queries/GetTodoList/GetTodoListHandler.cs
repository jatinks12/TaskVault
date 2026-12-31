using Backend_Todo.Application.Interfaces;
using Backend_Todo.Common.Enums;
using Backend_Todo.Common.Utility;
using Backend_Todo.Domain.Models;
using Backend_Todo.Domain.Models.Common;
using Backend_Todo.Persistence;
using MediatR;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend_Todo.Application.Managements.Todo.Queries.GetTodoList
{
    public class GetTodoListHandler : IRequestHandler<GetTodoListQuery , ResponseModel<TodoListVM>>
    {
        private readonly ITodoRepository _todoRepository;
        private readonly IUserManagerService _userManager;
        public GetTodoListHandler (ITodoRepository todoRepository , IUserManagerService userManager)
        {
            _todoRepository = todoRepository;
            _userManager = userManager;
        }
        public async Task<ResponseModel<TodoListVM>> Handle(GetTodoListQuery request , CancellationToken cancellationToken)
        {
            long loggedInUserId = _userManager.GetUserId();
            TodoListVM todoListVM = new TodoListVM();
            todoListVM = await _todoRepository.GetTodoListQueryAsync(request.currentPage , request.pageSize, loggedInUserId);
            return new ResponseModel<TodoListVM>
            {
                Error = true,
                StatusCode = StatusCodes.Status200OK,
                MessageId = SuccessMessages.Success.ToString(),
                MessageText = SuccessMessages.Success.GetEnumDescription().ToString(),
                Data = todoListVM,
            };
        }
    }
}
