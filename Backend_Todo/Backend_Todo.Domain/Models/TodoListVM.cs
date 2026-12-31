using Backend_Todo.Domain.Models.Entities;

namespace Backend_Todo.Domain.Models
{
    public class TodoListVM
    {
     public long TotalRecords { get; set; }
     public long TotalPages { get; set; }
     public long CurrentPage { get; set; }
     public long PageSize { get; set;  }
     public IEnumerable<TodoList> TodoLists { get; set; }
    }
}
