using System;
using System.Collections.Generic;
using System.Text;
using Backend_Todo.Domain.Models.Entities;
using Backend_Todo.Persistence;
using Backend_Todo.Common.Utility;
using Backend_Todo.Postgress.Common;
using Microsoft.Extensions.Options;
using System.Runtime.InteropServices.Marshalling;
using Backend_Todo.Domain;
using System.Data;
using Npgsql;
using Backend_Todo.Domain.Models.Common;
using Backend_Todo.Postgress.Extensions;

namespace Backend_Todo.Postgress
{
    public class TodoRepository : BaseRepository, ITodoRepository
    {
        protected override string TableName => DbTable.TodoList;
        protected override string DefaultOrderBy => "ORDER BY id DESC";

        public TodoRepository(IOptions<ConnectionSetting> configuration) : base(configuration.Value.DefaultConnection)
        {
        }
        public async Task<List<TodoList>> GetAllTodoListQueryAsync()
        {
            List<TodoList> todoList = new List<TodoList>();
            string commandQuery;
            commandQuery = $@"SELECT * FROM {TableName}";

            using (var reader = ExecuteDataReader(commandQuery))
            {
                while (reader.Read())
                {
                    todoList.Add(
                   new TodoList()
                   {
                       Id = reader.GetInt32(reader.GetOrdinal("id")),
                       Title = reader.GetString(reader.GetOrdinal("title")),
                       Description = reader.GetString(reader.GetOrdinal("description")),
                       CreatedDate = reader.GetDateTime(reader.GetOrdinal("created_date")),
                       UpdatedDate = reader.GetDateTime(reader.GetOrdinal("updated_date"))
                   });
                }
            }

            return todoList;
        }

        public async Task<bool> AddTodoListQueryAsync(TodoList todo)
        {
            string commandQuery = $@"INSERT INTO {TableName} (title , description , created_date , updated_date) VALUES(@title , @description , @CreatedDate , @UpdatedDate)";
            List<IDataParameter> commandParams = new List<IDataParameter>
            {
                new NpgsqlParameter("title",todo.Title),
                new NpgsqlParameter("description" , todo.Description),
                new NpgsqlParameter("CreatedDate" , todo.CreatedDate),
                new NpgsqlParameter("UpdatedDate" , todo.UpdatedDate)
            };
            int res = ExecuteNonQuery(commandQuery, commandParams);
            return res > 0;
        }

        public async Task<bool> UpdateTodoListQueryAsync(TodoList todo)
        {
            string commandQuery = $@"UPDATE {TableName} SET title = @title , description = @description , updated_date = @UpdatedDate WHERE id = @Id";

            List<IDataParameter> commandParams = new List<IDataParameter>
            {
                new NpgsqlParameter("Id" , todo.Id),
                new NpgsqlParameter("title",todo.Title),
                new NpgsqlParameter("description", todo.Description),
                new NpgsqlParameter("UpdatedDate",todo.UpdatedDate)
            };
            int res = ExecuteNonQuery(commandQuery, commandParams);
            return res > 0;
        }

        public async Task<TodoList> GetTodoByIdQueryAsync(long id)
        {
            string commandQuery = $@"SELECT * FROM {TableName} WHERE id = @Id";
            List<IDataParameter> commandParams = new List<IDataParameter>
            {
                new NpgsqlParameter("Id" , id),
            };
            TodoList todo = null;
            using (var reader = ExecuteDataReader(commandQuery, commandParams))
            {
                if (reader.Read())
                {
                    todo = new TodoList()
                    {
                        Id = reader.GetInt32(reader.GetOrdinal("id")),
                        Title = reader.GetString(reader.GetOrdinal("title")),
                        Description = reader.GetString(reader.GetOrdinal("description")),
                        CreatedDate = reader.GetDateTime(reader.GetOrdinal("created_date")),
                        UpdatedDate = reader.GetDateTime(reader.GetOrdinal("updated_date")),
                    };

                }
            }
            return todo;
        }

        public async Task<bool> DeleteTodoByIdQueryAsync(long id)
        {
            var commandQuery = $@"DELETE FROM {TableName} WHERE id = @Id";
            List<IDataParameter> commandParams = new List<IDataParameter>
            {
             new NpgsqlParameter("Id" , id)
            };
            var res = ExecuteNonQuery(commandQuery, commandParams);
            return res > 0; 
        }
}
}
