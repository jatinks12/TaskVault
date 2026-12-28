using Backend_Todo.Application.Interfaces;
using Backend_Todo.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Filters;
using Backend_Todo.Domain.Enums;
using Backend_Todo.Common.Exceptions;
using Backend_Todo.Common.Enums;
using Backend_Todo.Common.Utility;
using Microsoft.AspNetCore.Mvc;
namespace Backend_Todo.API.Helpers
{
    public class SystemAdminAuthorizeAttribute : AuthorizeAttribute , IAuthorizationFilter 
    {

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var userManager = context.HttpContext.RequestServices.GetService(typeof(IUserManagerService)) as UserManagerService;
            if (userManager != null)
            {
                if (userManager.GetUserType() != UserType.SystemAdmin && userManager.GetUserType() !=UserType.HeadQuarter)
                    throw new OperationNotAllowedException(ErrorMessages.AccessDenied.ToString(), ErrorMessages.AccessDenied.GetEnumDescription());
            }
            else
                context.Result = new UnauthorizedResult();
        }
    }
}
