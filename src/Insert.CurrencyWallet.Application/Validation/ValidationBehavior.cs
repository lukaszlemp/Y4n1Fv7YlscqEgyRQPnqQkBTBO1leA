using FluentValidation;
using FluentValidation.Results;
using MediatR;

namespace Insert.CurrencyWallet.Application.Validation;

internal class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validations;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validations)
    {
        this._validations = validations;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var validationFailures = _validations.Select(p => p.Validate(request))
            .Where(p => p.IsValid == false)
            .SelectMany(p => p.Errors)
            .ToList();

        if (validationFailures.Any())
        {
            throw new ValidationException(validationFailures);
        }

        return await next(cancellationToken);
    }
}