using MediatR;
using FluentValidation;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Text;
using Backend_Todo.Common.Enums;
using Backend_Todo.Common.Utility;

namespace Backend_Todo.Application.Helpers
{
    public class RequestValidationBehavior<TRequest, TResponse> :IPipelineBehavior<TRequest , TResponse> where TRequest :IRequest<TResponse>
    {
        private readonly IEnumerable<IValidator<TRequest>> _validators;

        public RequestValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
        {
            _validators = validators;
        }

        public Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            var context = new ValidationContext<TRequest>(request);

            var failures = _validators.Select(v => v.Validate(context)).SelectMany(result => result.Errors).Where(f => f != null).ToList();

            if(failures.Count != 0)
            {
                var firstFailure = failures.FirstOrDefault();
                if (Enum.TryParse<ErrorMessages>(firstFailure?.ErrorMessage, out var enumValue))
                    throw new Backend_Todo.Common.Exceptions.ValidationException(enumValue.ToString(), enumValue.GetEnumDescription());

                if (Enum.TryParse<FluentValidatorMessages>(firstFailure?.ErrorMessage, out var enumValueForFluent))
                    throw new Backend_Todo.Common.Exceptions.ValidationException(enumValueForFluent.ToString(), enumValueForFluent.GetEnumDescription());

                throw new Backend_Todo.Common.Exceptions.ValidationException(ErrorMessages.SomethingWentWrong.ToString(),firstFailure.ErrorMessage);
            }
            return next();
        }
    }
}
