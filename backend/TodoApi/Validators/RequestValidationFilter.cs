using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using TodoApi.Helpers;

namespace TodoApi.Validators;
public sealed class RequestValidationFilter<TRequest> : IAsyncActionFilter
    where TRequest : class
{
    private readonly IValidator<TRequest> _validator;

    public RequestValidationFilter(IValidator<TRequest> validator)
    {
        _validator = validator;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var request = context.ActionArguments.Values.OfType<TRequest>().FirstOrDefault();

        if (request is not null)
        {
            var result = await _validator.ValidateAsync(request, context.HttpContext.RequestAborted);

            if (!result.IsValid)
            {
                context.Result = new BadRequestObjectResult(
                    new ErrorResult(result.Errors.Select(e => e.ErrorMessage)));
                return;
            }
        }

        await next();
    }
}
