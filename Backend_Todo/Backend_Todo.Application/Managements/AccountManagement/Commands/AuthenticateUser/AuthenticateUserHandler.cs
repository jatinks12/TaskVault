using Backend_Todo.Application.Interfaces;
using Backend_Todo.Domain;
using Backend_Todo.Domain.Entities.User;
using Backend_Todo.Domain.Models.Account;
using Backend_Todo.Domain.Models.Common;
using Backend_Todo.Persistence;
using MediatR;
using Microsoft.Extensions.Options;
using Backend_Todo.Common.Enums;
using System;
using System.Collections.Generic;
using System.Text;
using Backend_Todo.Common.Utility;
using Backend_Todo.Common.Exceptions;
using Microsoft.AspNetCore.Http;
using Backend_Todo.Application.Helpers;

namespace Backend_Todo.Application.Managements.AccountManagement.Commands.AuthenticateUser
{
    public class AuthenticateUserHandler : IRequestHandler<AuthenticateUserCommand, ResponseModel<UserAuthResult>>
    {
        private readonly IAccountRepository _accountRepository;
        private readonly IUserManagerService _userManager;
        private readonly IOptions<ApplicationSetting> _applicationSetting; 

        public AuthenticateUserHandler(IAccountRepository accountRepository , IUserManagerService userManager , IOptions<ApplicationSetting> applicationSetting)
        {
            _accountRepository = accountRepository;
            _userManager = userManager;
            _applicationSetting = applicationSetting;
        }

        public async Task<ResponseModel<UserAuthResult>> Handle(AuthenticateUserCommand request , CancellationToken cancellationToken)
        {
            Users user = await _accountRepository.GetUserAuthorizationDetailByEmailQueryAsync(request.EmailId);
            if (user == null || user.Id <= 0) throw new UnauthorizedException(ErrorMessages.UnauthorizedUser.ToString(), ErrorMessages.UnauthorizedUser.GetEnumDescription());

            var bytes = Convert.FromBase64String(request.Password);
            string password = System.Text.Encoding.UTF8.GetString(bytes);
            if (PasswordHelper.Verify(password , user.Password))
            {
                UserAuthResult userAuth = new UserAuthResult();
                userAuth.AuthToken = _userManager.GenerateToken(user, _applicationSetting.Value.AuthenticationTokenSecret);
                return new ResponseModel<UserAuthResult>
                {
                    Error = false,
                    StatusCode = StatusCodes.Status202Accepted,
                    MessageId = SuccessMessages.AcceptSuccess.ToString(),
                    MessageText = SuccessMessages.AcceptSuccess.GetEnumDescription().ToString(),
                    Data = userAuth
                };
            }
            else
            {
                throw new OperationNotAllowedException(ErrorMessages.IncorrectPassword.ToString(), ErrorMessages.IncorrectPassword.GetEnumDescription());
            }
        }
    }
}
