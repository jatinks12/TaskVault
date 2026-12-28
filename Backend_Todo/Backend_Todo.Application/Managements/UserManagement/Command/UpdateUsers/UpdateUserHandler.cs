using AutoMapper;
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


namespace Backend_Todo.Application.Managements.UserManagement.Command.UpdateUsers
{
    public class UpdateUserHandler: IRequestHandler<UpdateUserCommand , ResponseModel>
    {
        public readonly IUserRepository _userRepository;
        public readonly IUserManagerService _userManager;
        public readonly IMapper _mapper; 
        public  UpdateUserHandler(IUserRepository userRepository , IUserManagerService userManager , IMapper mapper )
        {
            _userRepository = userRepository;
            _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
            _mapper = mapper;
        }

        public async Task<ResponseModel> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            UserType loggedInUserType = _userManager.GetUserType();
            if (loggedInUserType >= request.UserType)
            {
                throw new OperationNotAllowedException(ErrorMessages.AccessDenied.ToString(), ErrorMessages.AccessDenied.GetEnumDescription().ToString());
            }
        UserResponse userExist = await _userRepository.GetUserByIdQueryAsync(request.Id);

            if (userExist == null || userExist.Id <= 0) throw new NotFoundException(ErrorMessages.RecordNotFound.ToString(), ErrorMessages.RecordNotFound.GetEnumDescription());

            UserResponse newUser = _mapper.Map<UserResponse>(request);
            newUser.UpdatedDate = DateTime.UtcNow;
            newUser.UpdatedBy = _userManager.GetUserId();
            bool isUserUpdated = await _userRepository.UpdateUserQueryAsync(newUser);
            
            if(isUserUpdated)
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
                MessageText = ErrorMessages.SomethingWentWrong.GetEnumDescription().ToString(),
            };
            

        }
    }
}
