using Backend_Todo.Domain.Models.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend_Todo.Application.Managements.UserManagement.Command.ChangePassword
{
    public class ChangePasswordCommand :IRequest<ResponseModel>
    {
        public string CurrentPassword { get; set; }
        public string NewPassword { get; set; }
    }
}
