
using Backend_Todo.Domain.Models;
using Backend_Todo.Domain.Models.Common;
using Backend_Todo.Domain.Models.Entities;

namespace Backend_Todo.Persistence
{
    public interface ITodoRepository
    {
        Task<List<TodoList>> GetAllTodoListQueryAsync();
        Task<bool> AddTodoListQueryAsync(TodoList todoList);

        Task<bool> UpdateTodoListQueryAsync(TodoList todoList);

        Task<TodoList> GetTodoByIdQueryAsync(long id);

        Task<bool> DeleteTodoByIdQueryAsync(long id);
    }
}
