using System;
using System.Collections.Generic;
using System.Text;
namespace Backend_Todo.Domain.Models.Common
{
    public class BaseModel
    {
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; } 
    }
}
