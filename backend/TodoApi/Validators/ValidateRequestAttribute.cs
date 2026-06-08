using Microsoft.AspNetCore.Mvc;

namespace TodoApi.Validators;

public sealed class ValidateRequestAttribute<TRequest> : ServiceFilterAttribute
    where TRequest : class
{
    public ValidateRequestAttribute() : base(typeof(RequestValidationFilter<TRequest>))
    {
    }
}
