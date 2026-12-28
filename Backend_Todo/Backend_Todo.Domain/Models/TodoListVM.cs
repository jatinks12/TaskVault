using Backend_Todo.Domain.Models.Entities;

namespace Backend_Todo.Domain.Models
{
    public class TodoListVM
    {
     public long TotalRecords { get; set; }
     public long TotalPages { get; set; }
     public int CurrentPage { get; set; }
     public int PageSize { get; set;  }
     public IEnumerable<TodoList> TodoLists { get; set; }
    }
}
