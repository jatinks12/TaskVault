using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Backend_Todo.Common.Enums
{
    public enum SuccessMessages
    {
        [Description("Success")]
        Success,

        [Description("Accept Success")]
        AcceptSuccess,

        [Description("Fetch Success")]
        FetchSuccess,

        [Description("Add Success")]
        AddSuccess,

        [Description("Delete Success")]
        DeleteSuccess,

        [Description("Update Success")]
        UpdateSuccess,
    }
}
