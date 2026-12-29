using Backend_Todo.Domain.Entities.User;
using Backend_Todo.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend_Todo.Persistence
{
    public interface IUserRepository
    {
        public Task<UserListVM> GetAllUsersListQueryAsync(int currentPage, int PageSize, long LoggedInUser);
        public Task<bool> AddUserQueryAsync(Users user);
        public Task<UserResponse> GetUserByIdQueryAsync(long id);
        public Task<bool> UpdateUserQueryAsync(UserResponse user);
        public Task<bool> DeleteUserQueryAsync(UserResponse user);
        public Task<String> GetUserPasswordByIdQueryAsync(long id);
        public Task<bool> UpdateUserPasswordByIdQueryAsync(long id , string newPassword);

        public Task<long?> GetTokenVersionAsync(long id);
    }
}
