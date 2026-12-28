using System;
using System.Collections.Generic;
using System.Text;

namespace Backend_Todo.Common.Exceptions
{
    public class ApplicationException : Exception
    {
        public string MessageText { get; }

        public ApplicationException(string message, string messageText = "") : base(message)
        {
            MessageText = messageText;
        }
    }
    public class UnauthorizedException : Exception
    {
        public string MessageText { get; }
        public UnauthorizedException(string message, string messageText = "") : base(message)
        {
            MessageText = messageText;
        }

    }
    public class InternalServerException : Exception
    {
        public string MessageText { get; }
        public InternalServerException(string message, string messageText = "") : base(message)
        {
            MessageText = messageText;
        }
    }

    public class ValidationException : Exception
    {
        public string MessageText { get; }
        public ValidationException(string message, string messageText = "") : base(message)
        {
            MessageText = messageText;
        }
    }

    public class OperationNotAllowedException : Exception
    { 
      public string MessageText { get; }

        public OperationNotAllowedException(string message , string messageText = "") : base(message)
        {
            MessageText = messageText;
        }
    }

    public class NotFoundException : Exception
    {
        public string MessageText { get; }

        public NotFoundException(string message, string messageText = "") : base(message)
        {
            MessageText = messageText;
        }
    }


}




