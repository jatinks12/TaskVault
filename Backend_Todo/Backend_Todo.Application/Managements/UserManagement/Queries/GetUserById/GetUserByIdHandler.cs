using Backend_Todo.Application.Interfaces;
using Backend_Todo.Common.Enums;
using Backend_Todo.Common.Exceptions;
using Backend_Todo.Common.Utility;
using Backend_Todo.Domain.Entities.User;
using Backend_Todo.Domain.Models.Common;
using Backend_Todo.Persistence;
using MediatR;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend_Todo.Application.Managements.UserManagement.Queries.GetUserById
{
    public class GetUserByIdHandler : IRequestHandler<GetUserByIdQuery , ResponseModel<UserResponse>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IUserManagerService _userManager; 
        public GetUserByIdHandler(IUserRepository userRepository , IUserManagerService userManager)
        {
            _userRepository = userRepository;
            _userManager = userManager;
        }

        public async Task<ResponseModel<UserResponse>> Handle (GetUserByIdQuery request , CancellationToken cancellationToken)
        {
            UserResponse userResponse = new UserResponse();
            userResponse = await _userRepository.GetUserByIdQueryAsync(request.Id);
            if(userResponse == null)
            {
                throw new NotFoundException(ErrorMessages.RecordNotFound.ToString(), ErrorMessages.RecordNotFound.GetEnumDescription().ToString());
            }

            return new ResponseModel<UserResponse>()
            {
                Error = false,
                StatusCode = StatusCodes.Status200OK,
                MessageId = SuccessMessages.FetchSuccess.ToString(),
                MessageText = SuccessMessages.FetchSuccess.GetEnumDescription().ToString(),
                Data = userResponse
            };
        }
    }
}
