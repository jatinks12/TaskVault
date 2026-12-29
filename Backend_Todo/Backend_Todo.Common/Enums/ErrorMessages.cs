using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Backend_Todo.Common.Enums
{
    public enum ErrorMessages
    {
        [Description("Something went wrong")]
        SomethingWentWrong,

        [Description("Unauthorized User")]
        UnauthorizedUser,
        [Description("Password Incorrect")]
        IncorrectPassword,

        [Description("Record Not Found")]
        RecordNotFound,

        [Description("You are not authorized to access this functionality")]
        AccessDenied,
        [Description("You Bearer token failed due to deletion or updation in the user detail")]
        BearerAuthenticationFailed,
    }
}
