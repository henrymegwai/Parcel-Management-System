using FluentResults;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.Extensions.Logging;
using Parca.Application.Abstractions;
using Parca.Application.Dtos;
using Parca.Application.Features.ProcessingRule.Commands;
using Parca.Application.Mapper;
using Parca.Application.Models;
using Parca.Persistence.Common;
using Parca.Persistence.Repositories;

namespace Parca.Application.Features.ProcessingRule.CommandHandlers;

public class CreateProcessingRuleCommandHandler(IRepository<Domain.Entities.ProcessingRule> processingRuleRepository,
    IUnitOfWork unitOfWork,
    IValidator<CreateProcessingRuleCommand> validator, ILogger<CreateProcessingRuleCommandHandler> logger)
    : BaseCommandHandler<CreateProcessingRuleCommand, Response<ProcessingRuleDto>>(validator, logger)
{
    protected override async Task<Response<ProcessingRuleDto>> HandleCommandAsync(CreateProcessingRuleCommand request, CancellationToken cancellationToken)
    {
        // Check if processing rule with the same name already exists
        var existingRule = await processingRuleRepository.FirstOrDefaultAsync(
            r => r.Name.ToLower() == request.Name.ToLower(), cancellationToken);

        if (existingRule != null)
        {
            logger.LogWarning("Processing rule with name '{Name}' already exists", request.Name);
            return new Response<ProcessingRuleDto>(false, existingRule.MapToDto(), $"Processing rule with name '{request.Name}' already exists");
        }

        // Create new processing rule
        var processingRule = new Domain.Entities.ProcessingRule
        {
            Name = request.Name,
            Description = request.Description,
            HighValueThreshold = request.HighValueThreshold,
            IsActive = request.IsActive,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var createdRule = await processingRuleRepository.AddAsync(processingRule, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Processing rule '{Name}' created successfully with Id {Id}", 
            createdRule.Name, createdRule.Id);

        return new Response<ProcessingRuleDto>(true, createdRule.MapToDto(), "Processing rule created successfully");
    }

    protected override Response<ProcessingRuleDto> HandleValidationFailure(ValidationResult validationResult)
    {
        logger.LogError("Validation failed for CreateProcessingRuleCommand: {Errors}", validationResult.Errors);
        return new Response<ProcessingRuleDto>(false, null!, "Validation Failed",
            Result.Fail(validationResult.Errors.Select(x => x.ErrorMessage).ToList()));
    }
}
