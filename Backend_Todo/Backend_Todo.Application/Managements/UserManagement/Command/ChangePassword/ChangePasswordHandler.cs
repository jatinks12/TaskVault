using Backend_Todo.Application.Helpers;
using Backend_Todo.Application.Interfaces;
using Backend_Todo.Common.Enums;
using Backend_Todo.Common.Exceptions;
using Backend_Todo.Common.Utility;
using Backend_Todo.Domain.Models.Common;
using Backend_Todo.Persistence;
using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend_Todo.Application.Managements.UserManagement.Command.ChangePassword
{
    public class ChangePasswordHandler : IRequestHandler<ChangePasswordCommand, ResponseModel>
    {
        private readonly IUserRepository _userRepository;
        private readonly IUserManagerService _userManager;
        public ChangePasswordHandler(IUserRepository userRepository, IUserManagerService userManager)
        {
            _userRepository = userRepository;
            _userManager = userManager;
        }

        public async Task<ResponseModel> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
        {
            var currentBytes = Convert.FromBase64String(request.CurrentPassword);
            var NewBytes = Convert.FromBase64String(request.NewPassword);
            string currentPassword = System.Text.Encoding.UTF8.GetString(currentBytes);
            string NewPassword = System.Text.Encoding.UTF8.GetString(NewBytes);
            var loggedInUserId = _userManager.GetUserId();
            string UserDbPassword = await _userRepository.GetUserPasswordByIdQueryAsync(loggedInUserId);
            

            if ( !PasswordHelper.Verify(currentPassword, UserDbPassword))
            {
                throw new OperationNotAllowedException(ErrorMessages.AccessDenied.ToString(), ErrorMessages.AccessDenied.GetEnumDescription().ToString());
            }
            bool IsPasswordUpdated = await _userRepository.UpdateUserPasswordByIdQueryAsync(loggedInUserId,PasswordHelper.Hash(NewPassword) );
            if (IsPasswordUpdated)
            {
                return new ResponseModel()
                {
                    Error = false,
                    StatusCode = StatusCodes.Status200OK,
                    MessageId = SuccessMessages.UpdateSuccess.ToString(),
                    MessageText = SuccessMessages.UpdateSuccess.GetEnumDescription().ToString()
                };
            }


          
            return new ResponseModel()
            {
                Error = true,
                StatusCode = StatusCodes.Status500InternalServerError,
                MessageId = ErrorMessages.SomethingWentWrong.ToString(),
                MessageText = ErrorMessages.SomethingWentWrong.GetEnumDescription().ToString()
            };
        }

    }
}
