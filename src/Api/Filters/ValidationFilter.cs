#nullable enable
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace Api.Filters;

public sealed class ValidationFilter<T> : IEndpointFilter where T : class
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        foreach (var argument in context.Arguments)
        {
            if (argument is not T candidate)
                continue;

            var validator = context.HttpContext.RequestServices.GetService<IValidator<T>>();
            if (validator is null)
                continue;

            var result = await validator.ValidateAsync(candidate);
            if (!result.IsValid)
            {
                var errors = new Dictionary<string, string[]>();
                foreach (var failure in result.Errors)
                {
                    if (!errors.TryGetValue(failure.PropertyName, out var messages))
                    {
                        messages = System.Array.Empty<string>();
                    }

                    var list = new System.Collections.Generic.List<string>(messages) { failure.ErrorMessage };
                    errors[failure.PropertyName] = list.ToArray();
                }

                return Results.ValidationProblem(errors);
            }
        }

        return await next(context);
    }
}