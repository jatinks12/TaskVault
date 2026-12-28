using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Backend_Todo.Common.Enums
{
    public enum FluentValidatorMessages
    {
        [Description("Email address is required")]
        EmailRequired,
        [Description("Email address must be valid")]
        EmailInvalid,

        [Description("Password is required")]
        PasswordRequired,

        [Description("Title is required")]
        TitleRequired,

        [Description("Id Required")]
        IdRequired,
    }
}
