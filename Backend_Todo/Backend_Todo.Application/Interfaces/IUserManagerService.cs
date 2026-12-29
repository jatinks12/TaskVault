using Backend_Todo.Domain.Entities.User;
using Backend_Todo.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace Backend_Todo.Application.Interfaces
{
    public interface IUserManagerService
    {

        string GenerateToken(Users user, string tokenKey);
        long GetUserId();
        string GetUserName();
        string GetUserEmail();
        UserType GetUserType();
        ClaimsPrincipal GetUser();

        string GetTokenVersion();



    }
}
