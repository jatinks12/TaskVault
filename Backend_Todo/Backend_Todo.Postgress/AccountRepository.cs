using Backend_Todo.Common.Utility;
using Backend_Todo.Domain;
using Backend_Todo.Domain.Entities.User;
using Backend_Todo.Domain.Enums;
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
    public class AccountRepository :BaseRepository , IAccountRepository
    {
        public AccountRepository(IOptions<ConnectionSetting> configuration): base(configuration.Value.DefaultConnection)
        {
        }

        protected override string TableName => DbTable.Users;

        ///<summary>
        ///Gets the user authorization detail by email query asynchronous. (Developer:Jatin Kumar Sharam , Date: 17-Dec-2026)
        /// </summary>
        /// <param name="email">The email.</param>
        /// <returns></returns>
        
        public async Task<Users> GetUserAuthorizationDetailByEmailQueryAsync(string email)
        {
            Users user = new Users();
            string commandQuery = $@"SELECT * FROM {TableName} WHERE email = @Email";
            List<IDataParameter> commandParams = new List<IDataParameter> { new NpgsqlParameter("Email", email) };

            using (var reader = ExecuteDataReader(commandQuery, commandParams))
            {
                if(reader.Read())
                {
                    user.Id = reader.GetInt64("id");
                    user.Name = reader.IsDBNull("name") ? "" : reader.GetString("name");
                    user.Email = reader.IsDBNull("email") ? "" : reader.GetString("email");
                    user.UserType = reader.IsDBNull("user_type") ? UserType.None : (UserType)reader.GetInt16("user_type");
                    user.TokenVersion = reader.IsDBNull(reader.GetOrdinal("token_version")) ? 0 : reader.GetInt64(reader.GetOrdinal("token_version"));
                    user.Password = reader.IsDBNull("password") ? "" : reader.GetString("password");
                    user.CreatedDate = reader.IsDBNull("created_date") ? DateTime.MinValue : reader.GetDateTime("created_date");
                    user.UpdatedDate = reader.IsDBNull("updated_date") ? DateTime.MinValue : reader.GetDateTime("updated_date");
                }
            }
            return user; 
        }
    }
}
