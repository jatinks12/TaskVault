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
using Backend_Todo.Domain.Models;
using Backend_Todo.Domain.Entities.User;

namespace Backend_Todo.Postgress
{
    public class TodoRepository : BaseRepository, ITodoRepository
    {
        protected override string TableName => DbTable.TodoList;
        protected override string DefaultOrderBy => "ORDER BY id DESC";

        public TodoRepository(IOptions<ConnectionSetting> configuration) : base(configuration.Value.DefaultConnection)
        {
        }
        public async Task<List<TodoList>> GetAllTodoListQueryAsync(long userId)
        {
            List<TodoList> todoList = new List<TodoList>();
            string commandQuery;
            commandQuery = $@"SELECT * FROM {TableName} WHERE user_id = @userId";
            List<IDataParameter> commandParams = new List<IDataParameter>
            {
              new NpgsqlParameter("userId" , userId)
            };


            using (var reader = ExecuteDataReader(commandQuery , commandParams))
            {
                while (reader.Read())
                {
                    todoList.Add(
                   new TodoList()
                   {
                       Id = reader.GetInt32(reader.GetOrdinal("id")),
                       Title = reader.GetString(reader.GetOrdinal("title")),
                       Description = reader.GetString(reader.GetOrdinal("description")),
                       UserId = reader.GetInt32(reader.GetOrdinal("user_id")),
                       CreatedDate = reader.GetDateTime(reader.GetOrdinal("created_date")),
                       UpdatedDate = reader.GetDateTime(reader.GetOrdinal("updated_date"))
                   });
                }
            }

            return todoList;
        }

        public async Task<TodoListVM>GetTodoListQueryAsync(long currentPage , long pageSize , long userId)
        {
            TodoListVM todoListVM = new TodoListVM();
            long offset = pageSize * (currentPage - 1);
            string countQuery = $@"SELECT COUNT(*) FROM {TableName} WHERE user_id = @UserId";
            List<IDataParameter> commandParams = new List<IDataParameter>
            {
                new NpgsqlParameter("UserId" , userId)
            };
            var count = ExecuteScalar(countQuery, CommandType.Text, commandParams);
            todoListVM.TotalRecords = (long)count;
            todoListVM.CurrentPage = currentPage;
            todoListVM.PageSize = pageSize;
            todoListVM.TotalPages = pageSize > 0 ? (long)Math.Ceiling((long)count / (decimal)pageSize) : 0;
            List<TodoList> todoList = new List<TodoList>();
            String commandQuery = $@"SELECT * FROM {TableName} WHERE user_id = @UserId LIMIT {pageSize} OFFSET {offset}" ;

            using (var reader = ExecuteDataReader(commandQuery , commandParams))
            {
                while(reader.Read())
                {
                    todoList.Add(
                        new TodoList()
                        {
                            Id = reader.GetInt32(reader.GetOrdinal("id")),
                            Title = reader.GetString(reader.GetOrdinal("title")),
                            Description = reader.GetString(reader.GetOrdinal("description")),
                            UserId = reader.GetInt32(reader.GetOrdinal("user_id")),
                            CreatedDate = reader.GetDateTime(reader.GetOrdinal("created_date")),
                            UpdatedDate = reader.GetDateTime(reader.GetOrdinal("updated_date")),
                        }
                        );
                }
            }
            todoListVM.TodoLists = todoList;
            return todoListVM;
        }

        public async Task<bool> AddTodoListQueryAsync(TodoList todo)
        {
            string commandQuery = $@"INSERT INTO {TableName} (title , description , user_id , created_date , updated_date) VALUES(@title , @description  , @UserId, @CreatedDate , @UpdatedDate)";
            List<IDataParameter> commandParams = new List<IDataParameter>
            {
                new NpgsqlParameter("title",todo.Title),
                new NpgsqlParameter("description" , todo.Description),
                new NpgsqlParameter("UserId" , todo.UserId),
                new NpgsqlParameter("CreatedDate" , todo.CreatedDate),
                new NpgsqlParameter("UpdatedDate" , todo.UpdatedDate)
            };
            int res = ExecuteNonQuery(commandQuery, commandParams);
            return res > 0;
        }

        public async Task<bool> UpdateTodoListQueryAsync(TodoList todo)
        {
            string commandQuery = $@"UPDATE {TableName} SET title = @title , description = @description , updated_date = @UpdatedDate WHERE id = @Id And user_id = @UserId";

            List<IDataParameter> commandParams = new List<IDataParameter>
            {
                new NpgsqlParameter("Id" , todo.Id),
                new NpgsqlParameter("title",todo.Title),
                new NpgsqlParameter("UserId",todo.UserId),
                new NpgsqlParameter("description", todo.Description),
                new NpgsqlParameter("UpdatedDate",todo.UpdatedDate)
            };
            int res = ExecuteNonQuery(commandQuery, commandParams);
            return res > 0;
        }

        public async Task<TodoList> GetTodoByIdQueryAsync(long id , long userId)
        {
            string commandQuery = $@"SELECT * FROM {TableName} WHERE id = @Id And user_id = @UserId";
            List<IDataParameter> commandParams = new List<IDataParameter>
            {
                new NpgsqlParameter("Id" , id),
                new NpgsqlParameter("UserId" , userId),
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
                        UserId = reader.GetInt32(reader.GetOrdinal("user_id")),
                        CreatedDate = reader.GetDateTime(reader.GetOrdinal("created_date")),
                        UpdatedDate = reader.GetDateTime(reader.GetOrdinal("updated_date")),
                    };

                }
            }
            return todo;
        }

        public async Task<bool> DeleteTodoByIdQueryAsync(long id , long userId)
        {
            var commandQuery = $@"DELETE FROM {TableName} WHERE id = @Id And user_id = @UserId";
            List<IDataParameter> commandParams = new List<IDataParameter>
            {
             new NpgsqlParameter("Id" , id),
             new NpgsqlParameter("UserId" , userId),
            };
            var res = ExecuteNonQuery(commandQuery, commandParams);
            return res > 0; 
        }
}
}
