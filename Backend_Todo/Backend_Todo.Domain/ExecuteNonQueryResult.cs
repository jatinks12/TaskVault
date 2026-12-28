using System;
using System.Collections.Generic;
using System.Text;

namespace Backend_Todo.Domain
{
    public class ExecuteNonQueryResult<T>
    {
        public int CommandResult { get; set; }
        public T Output { get; set; }
    }
}
