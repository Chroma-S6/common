using FluentValidation;
using MediatR;

namespace Common.Validation;

public class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : class
    where TResponse : BaseResponse
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(next);

        if (!validators.Any()) throw new ApplicationException($"No validators found for type '{typeof(TRequest).Name}'");

        var context = new ValidationContext<TRequest>(request);

        var validationResults = await Task.WhenAll(
            validators.Select(v =>
                v.ValidateAsync(context, cancellationToken))).ConfigureAwait(false);

        var failures = validationResults
            .Where(r => r.Errors.Count > 0)
            .SelectMany(r => r.Errors)
            .ToList();

        if (failures.Count > 0)
        {
            return Activator.CreateInstance<TResponse>() with
            {
                FailureType = FailureType.User,
                FailureReasons = failures.Select(f => f.ErrorMessage).ToList(),
            };
        }
        return await next().ConfigureAwait(false);
    }
}