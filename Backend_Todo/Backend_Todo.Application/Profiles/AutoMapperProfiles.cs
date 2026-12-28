using AutoMapper;
using Backend_Todo.Application.Managements.Todo.Commands.AddTodoList;
using Backend_Todo.Application.Managements.Todo.Commands.UpdateTodoList;
using Backend_Todo.Application.Managements.UserManagement.Command.AddUsers;
using Backend_Todo.Application.Managements.UserManagement.Command.UpdateUsers;
using Backend_Todo.Domain.Entities.User;
using Backend_Todo.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend_Todo.Application.Profiles
{
    public class AutoMapperProfiles :Profile
    {
          public AutoMapperProfiles()
        {
            CreateMap<AddTodoListCommand, TodoList>();
            CreateMap<UpdateTodoListCommand, TodoList>();
            CreateMap<AddUserCommand, Users>();
            CreateMap<UpdateUserCommand, UserResponse>();
        }
    }
}
