using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Aheyahey.Api.Filters;

internal sealed class ValidationFilter : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var http = context.HttpContext;
        foreach (var value in context.ActionArguments.Values)
        {
            if (value is null) continue;
            var type = typeof(IValidator<>).MakeGenericType(value.GetType());
            if (http.RequestServices.GetService(type) is not IValidator validator) continue;

            var result = await validator.ValidateAsync(new ValidationContext<object>(value), http.RequestAborted);
            foreach (var error in result.Errors)
                context.ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
        }

        if (!context.ModelState.IsValid)
        {
            context.Result = new BadRequestObjectResult(new ValidationProblemDetails(context.ModelState));
            return;
        }

        await next();
    }
}