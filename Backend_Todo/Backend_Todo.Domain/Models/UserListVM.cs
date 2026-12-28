using Backend_Todo.Domain.Entities.User;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend_Todo.Domain.Models
{
    public class UserListVM
    {
        public long TotalRecords { get; set; }
        public long TotalPages { get; set; }
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
        public List<UserResponse>Users { get; set; }
    }
}
