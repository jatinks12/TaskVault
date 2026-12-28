using System;
using System.Collections.Generic;
using System.Text;

namespace Backend_Todo.Domain
{
    public class ApplicationSetting
    {
        public string AuthenticationTokenSecret { get; set; }
    }
    public class ConnectionSetting
    {
        public string DefaultConnection { get; set; }
    }
}
