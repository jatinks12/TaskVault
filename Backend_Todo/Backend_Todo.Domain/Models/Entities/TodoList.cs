using Backend_Todo.Domain.Models.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend_Todo.Domain.Models.Entities
{
    public class TodoList : BaseModel
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public long UserId { get; set; }
    }
}
