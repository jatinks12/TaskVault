using Backend_Todo.Common.Exceptions;
using Backend_Todo.Domain.Models.Common;
using System.Net;
using Newtonsoft.Json;
namespace Backend_Todo.API.Middlewares
{
    public class ErrorHandling
    {
        private readonly RequestDelegate _next;
        public ErrorHandling(RequestDelegate next)
        {
            _next = next;
        }
        public async Task Invoke(HttpContext httpContext)
        {
            try
            {
                await _next(httpContext);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(httpContext, ex);
            }
        }



        private static Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            var statusCode = HttpStatusCode.InternalServerError;
            var errorMessage = "Somethingwentwrong";
            var errorMessageText = "Something went wrong";
            if (ex.Message != null) { errorMessage = ex.Message; }

            switch (ex)
            {
                case InternalServerException e:
                    statusCode = HttpStatusCode.InternalServerError;
                    errorMessage = e.Message;
                    errorMessageText = e.MessageText;
                    break;

                case ValidationException e:
                    statusCode = HttpStatusCode.BadRequest;
                    errorMessage = e.Message;
                    errorMessageText = e.MessageText;
                    break;

                case UnauthorizedException e:
                    statusCode = HttpStatusCode.Unauthorized;
                    errorMessage = e.Message;
                    errorMessageText = e.MessageText;
                    break;

                case OperationNotAllowedException e:
                    statusCode = HttpStatusCode.Forbidden;
                    errorMessage = e.Message;
                    errorMessageText = e.MessageText;
                    break;


            }

            string result = JsonConvert.SerializeObject(new ResponseModel
            {
                Error = true,
                StatusCode = (int)statusCode,
                MessageId = errorMessage, 
                MessageText = errorMessageText 
            });
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)statusCode;

            return context.Response.WriteAsync(result);
        }
    }
}
