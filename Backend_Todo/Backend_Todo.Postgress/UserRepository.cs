using Backend_Todo.Common.Utility;
using Backend_Todo.Domain;
using Backend_Todo.Domain.Entities.User;
using Backend_Todo.Domain.Enums;
using Backend_Todo.Domain.Models;
using Backend_Todo.Persistence;
using Backend_Todo.Postgress.Common;
using Backend_Todo.Postgress.Extensions;
using Microsoft.Extensions.Options;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Backend_Todo.Postgress
{
    public class UserRepository : BaseRepository, IUserRepository
    {
        protected override string TableName => DbTable.Users;

        public UserRepository(IOptions<ConnectionSetting> configuration) : base(configuration.Value.DefaultConnection)
        {
        }

        private UserResponse MapUserVM(IDataReader reader)
        {
            return new UserResponse()
            {
                Id = reader.GetInt32(reader.GetOrdinal("id")),
                Name = reader.IsDBNull(reader.GetOrdinal("name")) ? "" : reader.GetString(reader.GetOrdinal("name")),
                Email = reader.IsDBNull(reader.GetOrdinal("email")) ? "" : reader.GetString(reader.GetOrdinal("email")),
                UserType = reader.IsDBNull("user_type") ? UserType.None : (UserType)reader.GetInt16("user_type"),
                CreatedDate = reader.IsDBNull("created_date") ? DateTime.MinValue : reader.GetDateTime("created_date"),
                UpdatedDate = reader.IsDBNull("updated_date") ? DateTime.MinValue : reader.GetDateTime("updated_date"),
                CreatedBy = reader.IsDBNull(reader.GetOrdinal("created_by"))?-1 : reader.GetInt32(reader.GetOrdinal("created_by")),
                UpdatedBy = reader.IsDBNull(reader.GetOrdinal("updated_by"))?-1 : reader.GetInt32(reader.GetOrdinal("updated_by")),
            };
        }

        public async Task<UserListVM> GetAllUsersListQueryAsync(int pageNo, int pageSize, long loggedInUserId)
        {
            UserListVM userList = new UserListVM();
            int offset = pageSize * (pageNo - 1);
            String whereClause = $@" Where user_type != {(int)UserType.SystemAdmin} AND id!=@UserId";
            List<IDataParameter> commandParams = new List<IDataParameter> { new NpgsqlParameter("UserId", loggedInUserId) };

            string countQuery = $@"SELECT COUNT(*) FROM {TableName} {whereClause}";
            var count = ExecuteScalar(countQuery, CommandType.Text, commandParams);
            userList.TotalRecords = (long)count;
            userList.CurrentPage = pageNo;
            userList.PageSize = pageSize;
            userList.TotalPages = pageSize > 0 ? (long)Math.Ceiling((long)count / (decimal)pageSize) : 0;
            List<UserResponse> users = new List<UserResponse>();
            String commandQuery = $@"SELECT * FROM {TableName} {whereClause} LIMIT {pageSize} OFFSET {offset}";

            using (var reader = ExecuteDataReader(commandQuery, commandParams))
            {
                while (reader.Read())
                {
                    users.Add(MapUserVM(reader));
                }
            }
            userList.Users = users;
            return userList;
        }

        public async Task<bool> AddUserQueryAsync(Users user)
        {
            string commandQuery = $@"INSERT INTO {TableName} (name , email , password , user_type , created_date , updated_date , created_by , updated_by) VALUES(@UserName , @Email , @Password , @UserType , @CreatedDate , 
                                     @UpdatedDate , @CreatedBy , @UpdatedBy)";
            List<IDataParameter> commandParams = new List<IDataParameter>
            {
              new NpgsqlParameter("UserName" , user.Name),
              new NpgsqlParameter("Email" , user.Email),
              new NpgsqlParameter("Password" , user.Password),
              new NpgsqlParameter("UserType", (int)user.UserType),
              new NpgsqlParameter("CreatedDate",user.CreatedDate),
              new NpgsqlParameter("UpdatedDate",user.UpdatedDate),
              new NpgsqlParameter("CreatedBy",user.CreatedBy),
              new NpgsqlParameter("UpdatedBy", user.UpdatedBy)
            };
            int rowsAffected = ExecuteNonQuery(commandQuery, commandParams);
            return rowsAffected > 0;
        }

        public async Task<UserResponse>GetUserByIdQueryAsync(long id)
        {
            UserResponse user = new UserResponse();
            string commandQuery = $@"SELECT * FROM {TableName} WHERE id = @Id";
            List<IDataParameter> commandParams = new List<IDataParameter> { new NpgsqlParameter("Id", id) };

            using (var reader = ExecuteDataReader(commandQuery , commandParams))
            {
                if(reader.Read())
                {
                    user = MapUserVM(reader);
                }
            }
            return user;
        }

        public async Task<bool> UpdateUserQueryAsync(UserResponse user)
        {
            string commandQuery = $@"UPDATE {TableName} SET name = @UserName , email = @Email , user_type = @UserType , token_version = token_version+1 , updated_by=@updatedBy , updated_date = @updatedDate WHERE id = @Id";

            List<IDataParameter> commandParams = new List<IDataParameter>
            {
                new NpgsqlParameter("Id" , user.Id),
                new NpgsqlParameter("UserName",user.Name),
                new NpgsqlParameter("Email", user.Email),
                new NpgsqlParameter("UserType",(int)user.UserType),
                new NpgsqlParameter("updatedBy",user.UpdatedBy),
                new NpgsqlParameter("updatedDate",user.UpdatedDate),

            };
            int rowsAffected = ExecuteNonQuery(commandQuery, commandParams);
            return rowsAffected > 0;
        }

        public async Task<bool> DeleteUserQueryAsync(UserResponse user)
        {
            string commandQuery = $"DELETE FROM {TableName} WHERE id = @Id";
            List<IDataParameter> commandParams = new List<IDataParameter>
            {
                new NpgsqlParameter("Id",user.Id)
            };
            int rowsAffected = ExecuteNonQuery(commandQuery, commandParams);
            return rowsAffected > 0;
        }

        public async Task<string>  GetUserPasswordByIdQueryAsync(long id)
        {
            string user = "" ;
            string commandQuery = $@"SELECT password FROM {TableName} WHERE id = @Id";
            List<IDataParameter> commandParams = new List<IDataParameter> { new NpgsqlParameter("Id", id) };
            using (var reader = ExecuteDataReader(commandQuery , commandParams))
            {
                if(reader.Read())
                {
                    user = reader.IsDBNull(reader.GetOrdinal("password"))?"":reader.GetString(reader.GetOrdinal("password"));
                }
            }
            return user;

        }

        public async Task<bool> UpdateUserPasswordByIdQueryAsync(long id , string newPassword)
        {
            string commandQuery = $@"UPDATE {TableName} SET password = @Password WHERE id = @Id";
            List<IDataParameter> commandParams = new List<IDataParameter>
            {
                new NpgsqlParameter("Id" , id),
                new NpgsqlParameter("Password" , newPassword),
            };
            int rowAffected = ExecuteNonQuery(commandQuery, commandParams);
            return rowAffected > 0;
        }

        public async Task<long?> GetTokenVersionAsync(long id)
        {
            long? tokenVersion = null;
            string commandQuery = $@"SELECT token_version FROM {TableName} WHERE id = @Id";
            List<IDataParameter> commandParams = new List<IDataParameter> { new NpgsqlParameter("Id", id) };
            using (var reader = ExecuteDataReader(commandQuery , commandParams))
            {
                if(reader.Read())
                {
                    tokenVersion = reader.IsDBNull(reader.GetOrdinal("token_version")) ? null : reader.GetInt64(reader.GetOrdinal("token_version"));
                }
            }
            return tokenVersion;
        }
    }
}
