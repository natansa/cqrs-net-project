using MediatR;
using System.ComponentModel.DataAnnotations;
using Api.Exceptions;

namespace Api.Behaviors;

public class ValidationBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var validationContext = new ValidationContext(request);
        var validationResults = new List<ValidationResult>();

        var isValid = Validator.TryValidateObject(
            request,
            validationContext,
            validationResults,
            validateAllProperties: true);

        if (!isValid)
        {
            var errors = validationResults
                .SelectMany(result =>
                {
                    var members = result.MemberNames?.Any() == true
                        ? result.MemberNames
                        : ["request"];

                    return members.Select(member => new KeyValuePair<string, string>(
                        member,
                        result.ErrorMessage ?? "Valor invalido."));
                })
                .GroupBy(x => x.Key, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(x => x.Value).Distinct().ToArray(),
                    StringComparer.OrdinalIgnoreCase);

            throw new RequestValidationException(errors);
        }

        return await next();
    }
}

