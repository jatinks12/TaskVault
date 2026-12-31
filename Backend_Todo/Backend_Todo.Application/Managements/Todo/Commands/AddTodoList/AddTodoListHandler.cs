using Backend_Todo.Application.Interfaces;
using Backend_Todo.Domain.Models.Common;
using Backend_Todo.Persistence;
using MediatR;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using Backend_Todo.Common.Enums;
using Backend_Todo.Common.Utility;
using Microsoft.AspNetCore.Http;

namespace Backend_Todo.Application.Managements.Todo.Commands.AddTodoList
{
    public class AddTodoListHandler : IRequestHandler<AddTodoListCommand, ResponseModel>
    {
        public readonly ITodoRepository _todoRepository;
        public readonly IMapper _mapper;

        private readonly IUserManagerService _managerServices;

        public AddTodoListHandler(ITodoRepository todoRepository , IMapper mapper , IUserManagerService managerServices)
        {
            _todoRepository = todoRepository;
            _mapper = mapper;
            _managerServices = managerServices;
        }

        public async Task<ResponseModel> Handle(AddTodoListCommand request, CancellationToken cancellationToken)
        {
            Domain.Models.Entities.TodoList todolist = _mapper.Map<Domain.Models.Entities.TodoList>(request);

            todolist.CreatedDate = todolist.UpdatedDate = DateTime.UtcNow;
            todolist.UserId = _managerServices.GetUserId();

            bool isAdded = await _todoRepository.AddTodoListQueryAsync(todolist);

            if(isAdded)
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
                 Error =  true, 
                 MessageId=ErrorMessages.SomethingWentWrong.ToString(),
                 MessageText = ErrorMessages.SomethingWentWrong.GetEnumDescription().ToString(),
                 StatusCode = StatusCodes.Status500InternalServerError
                };

            }
        }
}
}
