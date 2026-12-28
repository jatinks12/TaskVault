using AutoMapper;
using Backend_Todo.Application.Helpers;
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
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend_Todo.Application.Managements.UserManagement.Command.AddUsers
{
    public class AddUserCommandHandler : IRequestHandler<AddUserCommand, ResponseModel>
    {
        public readonly IUserRepository _userRepository;
        public readonly IMapper _mapper;
        private readonly IUserManagerService _userManager;

        public AddUserCommandHandler(IUserRepository userRepository, IMapper mapper, IUserManagerService userAccessor)
        {
            _userRepository = userRepository;
            _mapper = mapper;
            _userManager = userAccessor;
        }


        ///<summary>
        ///Handles a request
        /// </summary>
        /// <param name="request"> The request </param> 
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>
        /// Response from the request
        /// </returns>

        public async Task<ResponseModel> Handle(AddUserCommand request, CancellationToken cancellationToken)
        {
            UserType loggedInUserType = _userManager.GetUserType();
            if (loggedInUserType >= request.UserType)
            {
                throw new OperationNotAllowedException(ErrorMessages.AccessDenied.ToString(), ErrorMessages.AccessDenied.GetEnumDescription().ToString());
            }
            Users User = _mapper.Map<Users>(request);
            var bytes = Convert.FromBase64String(request.Password);
            string password = System.Text.Encoding.UTF8.GetString(bytes);
            User.Password = PasswordHelper.Hash(password);
            User.CreatedDate = User.UpdatedDate = DateTime.UtcNow;
            User.CreatedBy = User.UpdatedBy = _userManager.GetUserId();
            bool isUserAdded = await _userRepository.AddUserQueryAsync(User);
            if (isUserAdded)
            {
                return new ResponseModel()
                {
                    Error = false,
                    StatusCode = StatusCodes.Status200OK,
                    MessageId = SuccessMessages.AddSuccess.ToString(),
                    MessageText = SuccessMessages.AddSuccess.GetEnumDescription().ToString()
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
