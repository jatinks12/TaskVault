using AutoMapper;
using Backend_Todo.Application.Interfaces;
using Backend_Todo.Common.Enums;
using Backend_Todo.Common.Utility;
using Backend_Todo.Domain.Models.Common;
using Backend_Todo.Persistence;
using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend_Todo.Application.Managements.Todo.Commands.UpdateTodoList
{
    public class UpdateTodoListHandler : IRequestHandler<UpdateTodoListCommand , ResponseModel>
    {
        public readonly ITodoRepository _todoRepository;
        public readonly IMapper _mapper;
        private readonly IUserManagerService _userManager;

        public UpdateTodoListHandler (ITodoRepository todoRepository , IMapper mapper , IUserManagerService userManager)
        {
            _todoRepository = todoRepository;
            _mapper = mapper;
            _userManager = userManager;
        }

        public async Task<ResponseModel> Handle(UpdateTodoListCommand request , CancellationToken cancellationToken)
        {
            Domain.Models.Entities.TodoList todolist = _mapper.Map<Domain.Models.Entities.TodoList>(request);
            todolist.UpdatedDate = DateTime.UtcNow;
            todolist.UserId = _userManager.GetUserId();
            bool isAdded = await _todoRepository.UpdateTodoListQueryAsync(todolist);

            if (isAdded)
            {
                return new ResponseModel()
                {
                    Error = false,
                    MessageId = SuccessMessages.AddSuccess.ToString(),
                    MessageText = SuccessMessages.AddSuccess.GetEnumDescription().ToString(),
                    StatusCode = StatusCodes.Status200OK
                };
            }
            else
            {
                return new ResponseModel()
                {
                    Error = true,
                    MessageId = ErrorMessages.SomethingWentWrong.ToString(),
                    MessageText = ErrorMessages.SomethingWentWrong.GetEnumDescription().ToString(),
                    StatusCode = StatusCodes.Status500InternalServerError
                };
            }
        }
    }
}
