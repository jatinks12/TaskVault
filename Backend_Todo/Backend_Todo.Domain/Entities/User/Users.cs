using Backend_Todo.Domain.Enums;
using Backend_Todo.Domain.Models.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend_Todo.Domain.Entities.User
{
    public  class Users :BaseModel
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public UserType UserType { get; set; }
        public long TokenVersion { get; set; }
        public long? CreatedBy { get; set; }
        public long? UpdatedBy { get; set; }
    }
}
