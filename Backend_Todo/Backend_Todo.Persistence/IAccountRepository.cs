using Backend_Todo.Domain.Entities.User;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend_Todo.Persistence
{
    public interface IAccountRepository
    {
        Task<Users> GetUserAuthorizationDetailByEmailQueryAsync(string email); 
    }
}
