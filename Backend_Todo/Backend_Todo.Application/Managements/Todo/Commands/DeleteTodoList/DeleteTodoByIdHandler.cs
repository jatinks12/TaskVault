using Backend_Todo.Application.Interfaces;
using Backend_Todo.Common.Enums;
using Backend_Todo.Common.Exceptions;
using Backend_Todo.Common.Utility;
using Backend_Todo.Domain.Models.Common;
using Backend_Todo.Domain.Models.Entities;
using Backend_Todo.Persistence;
using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend_Todo.Application.Managements.Todo.Commands.DeleteTodoList
{
    public class DeleteTodoByIdHandler : IRequestHandler<DeleteTodoByIdCommand , ResponseModel>
    {
        private readonly ITodoRepository _todoRepository;
        private readonly IUserManagerService _userManager;
        
        public DeleteTodoByIdHandler(ITodoRepository todoRepository , IUserManagerService userManager)
        {
            _todoRepository = todoRepository;
            _userManager = userManager;
        }

        public async Task<ResponseModel> Handle(DeleteTodoByIdCommand request , CancellationToken cancellationToken)
        {
            long loggedInUserId = _userManager.GetUserId();
            TodoList todo = await _todoRepository.GetTodoByIdQueryAsync(request.Id , loggedInUserId);
            if (todo == null || todo.Id == 0)
                throw new NotFoundException(ErrorMessages.RecordNotFound.ToString(), ErrorMessages.RecordNotFound.GetEnumDescription().ToString());

            bool res= await _todoRepository.DeleteTodoByIdQueryAsync(request.Id , loggedInUserId);

            if(res)
            {
                return new ResponseModel()
                {
                    Error = false,
                    StatusCode = StatusCodes.Status200OK,
                    MessageId = SuccessMessages.DeleteSuccess.ToString(),
                    MessageText = SuccessMessages.DeleteSuccess.GetEnumDescription().ToString(),
                };

            }
            else
            {
                return new ResponseModel()
                {
                    Error = true,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    MessageId = ErrorMessages.SomethingWentWrong.ToString(),
                    MessageText = ErrorMessages.SomethingWentWrong.GetEnumDescription().ToString(),
                };

            }
        }
    }
}
