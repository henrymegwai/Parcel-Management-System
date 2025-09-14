using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.Extensions.Logging;
using Parca.Application.Interfaces;

namespace Parca.Application.Abstractions;

public abstract class BaseCommandHandler<TCommand, TResponse>(IValidator<TCommand>? validator, ILogger logger)
    : ICommandHandler<TCommand, TResponse>
    where TCommand : ICommand<TResponse>
    where TResponse : notnull
{
    public async Task<TResponse> Handle(TCommand request, CancellationToken cancellationToken)
    {
        // Validate the request
        if (validator != null)
        {
            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                logger.LogWarning("Validation failed for {Command}: {Errors}", typeof(TCommand).Name,
                    validationResult.Errors);
                return HandleValidationFailure(validationResult);
            }
        }

        // Log the start of handling
        logger.LogInformation("Handling {Command}", typeof(TCommand).Name);

        // Execute the specific logic
        var response = await HandleCommandAsync(request, cancellationToken);

        // Log the end of handling
        logger.LogInformation("Handled {Command}", typeof(TCommand).Name);

        return response;
    }

    /// <summary>
    /// Implement this method to handle the specific logic for the command.
    /// </summary>
    protected abstract Task<TResponse> HandleCommandAsync(TCommand request, CancellationToken cancellationToken);

    /// <summary>
    /// Handle validation failure. Override this method if needed.
    /// </summary>
    protected virtual TResponse HandleValidationFailure(FluentValidation.Results.ValidationResult validationResult)
    {
        throw new ValidationException(validationResult.Errors);
    }
}