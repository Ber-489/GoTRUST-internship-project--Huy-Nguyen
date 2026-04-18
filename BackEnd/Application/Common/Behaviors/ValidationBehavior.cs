using FluentValidation;
using MediatR;

namespace EduPay.Application.Common.Behaviors;

/// <summary>
/// MediatR pipeline behavior that runs FluentValidation before executing handlers.
/// This keeps endpoint code clean and ensures consistent validation errors.
/// </summary>
public sealed class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (_validators.Any())
        {
            var context = new ValidationContext<TRequest>(request);
            var results = await Task.WhenAll(_validators.Select(v => v.ValidateAsync(context, cancellationToken)));
            var failures = results.SelectMany(r => r.Errors).Where(f => f is not null).ToList();

            if (failures.Count != 0)
            {
                // Throwing makes our exception middleware return a 400 with details.
                throw new FluentValidation.ValidationException(failures);
            }
        }

        return await next();
    }
}

