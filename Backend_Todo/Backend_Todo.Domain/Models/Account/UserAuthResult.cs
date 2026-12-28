using System;
using System.Collections.Generic;
using System.Text;

namespace Backend_Todo.Domain.Models.Account
{
    public class UserAuthResult
    {
        public string TokenType { get => "Bearer"; }
        public string AuthToken { get; set; }
    }
}
