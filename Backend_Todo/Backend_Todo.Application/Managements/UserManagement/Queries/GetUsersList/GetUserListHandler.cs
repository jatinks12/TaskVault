using AutoMapper;
using Backend_Todo.Application.Interfaces;
using Backend_Todo.Common.Enums;
using Backend_Todo.Common.Utility;
using Backend_Todo.Domain.Enums;
using Backend_Todo.Domain.Models;
using Backend_Todo.Domain.Models.Common;
using Backend_Todo.Persistence;
using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend_Todo.Application.Managements.UserManagement.Queries.GetUsersList
{
    public class GetUserListHandler : IRequestHandler<GetUsersListQuery , ResponseModel<UserListVM>>
    {
        public readonly IUserRepository _userRepository;
        public readonly IMapper _mapper;
        private readonly IUserManagerService _userManager;


        public GetUserListHandler(IUserRepository  userRepository , IMapper mapper , IUserManagerService userManager )
        {
            _userRepository = userRepository;
            _mapper = mapper;
            _userManager = userManager;
        }

        public async Task<ResponseModel<UserListVM>>Handle(GetUsersListQuery request , CancellationToken cancellationToken)
        {
            UserListVM finalUserList = new UserListVM();
            UserType LoggeduserType = _userManager.GetUserType();
            finalUserList = await _userRepository.GetAllUsersListQueryAsync(request.CurrentPage, request.PageSize, _userManager.GetUserId());
            return new ResponseModel<UserListVM>()
            {
                Error = false, 
                StatusCode = StatusCodes.Status200OK,
                MessageId = SuccessMessages.FetchSuccess.ToString(),
                MessageText = SuccessMessages.FetchSuccess.GetEnumDescription().ToString(),
                Data = finalUserList
            };
        }

    }
}
