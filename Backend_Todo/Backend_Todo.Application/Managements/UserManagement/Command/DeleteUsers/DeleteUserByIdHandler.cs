using Backend_Todo.Application.Interfaces;
using Backend_Todo.Common.Enums;
using Backend_Todo.Common.Exceptions;
using Backend_Todo.Common.Utility;
using Backend_Todo.Domain.Entities.User;
using Backend_Todo.Domain.Enums;
using Backend_Todo.Domain.Models.Common;
using Backend_Todo.Persistence;
using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend_Todo.Application.Managements.UserManagement.Command.DeleteUsers
{
    public class DeleteUserByIdHandler : IRequestHandler<DeleteUserByIdCommand , ResponseModel>
    {
        private readonly IUserRepository _userRepository;
        private readonly IUserManagerService _userManager;
        public DeleteUserByIdHandler(IUserRepository userRepository , IUserManagerService userManager)
        {
            _userRepository = userRepository;
            _userManager = userManager;
        }
        public async Task<ResponseModel>Handle(DeleteUserByIdCommand request , CancellationToken cancellationToken)
        {
            UserType loggedInUserType = _userManager.GetUserType();
            long loggedInUserId = _userManager.GetUserId();
            UserResponse dbUser = await _userRepository.GetUserByIdQueryAsync(request.Id);
            if(dbUser.Id == loggedInUserId || loggedInUserType >= dbUser.UserType)
            {
                throw new OperationNotAllowedException(ErrorMessages.AccessDenied.ToString(), ErrorMessages.AccessDenied.GetEnumDescription().ToString());
            }
            if (dbUser == null || dbUser.Id <= 0) throw new NotFoundException(ErrorMessages.RecordNotFound.ToString(), ErrorMessages.RecordNotFound.GetEnumDescription());
            bool isDelete = await _userRepository.DeleteUserQueryAsync(dbUser);
            if (isDelete)
            {
                return new ResponseModel()
                {
                    Error = false,
                    StatusCode = StatusCodes.Status200OK,
                    MessageId = SuccessMessages.DeleteSuccess.ToString(),
                    MessageText = SuccessMessages.DeleteSuccess.GetEnumDescription().ToString()
                };
            }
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
