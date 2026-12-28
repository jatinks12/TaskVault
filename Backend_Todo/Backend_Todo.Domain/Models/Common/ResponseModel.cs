using System;
using System.Collections.Generic;
using System.Text;

namespace Backend_Todo.Domain.Models.Common
{
   public class ResponseModel<T>
    {
        public bool Error { get; set;  }
        public int StatusCode { get; set;  }
        public string MessageId { get; set;  }
        public string MessageText { get; set; } 
        public T?Data { get; set; }
    }
    public class ResponseModel
    {
        public bool Error { get; set; }
        public int StatusCode { get; set; }
        public string MessageId { get; set; }
        public string MessageText { get; set; }
    }
}
