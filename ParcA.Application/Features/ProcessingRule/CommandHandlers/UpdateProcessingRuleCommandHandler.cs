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

public class UpdateProcessingRuleCommandHandler(IRepository<Domain.Entities.ProcessingRule> processingRuleRepository,
    IUnitOfWork unitOfWork,
    IValidator<UpdateProcessingRuleCommand> validator, ILogger<UpdateProcessingRuleCommandHandler> logger)
    : BaseCommandHandler<UpdateProcessingRuleCommand, Response<ProcessingRuleDto>>(validator, logger)
{
    protected override async Task<Response<ProcessingRuleDto>> HandleCommandAsync(UpdateProcessingRuleCommand request,
        CancellationToken cancellationToken)
    {
        try
        {


            // Get existing processing rule
            var existingRule = await processingRuleRepository.GetByIdAsync(request.Id, cancellationToken);
            if (existingRule == null)
            {
                logger.LogWarning("Processing rule with id '{Id}' not found", request.Id);
                return new Response<ProcessingRuleDto>(false, null!,
                    $"Processing rule with id '{request.Id}' not found");
            }

            // Check if name is being changed and if the new name already exists
            if (existingRule.Name.ToLower() != request.Name.ToLower())
            {
                var duplicateRule = await processingRuleRepository.FirstOrDefaultAsync(
                    r => r.Name.ToLower() == request.Name.ToLower() && r.Id != request.Id, cancellationToken);

                if (duplicateRule != null)
                {
                    logger.LogWarning("Processing rule with name '{Name}' already exists", request.Name);
                    return new Response<ProcessingRuleDto>(false, duplicateRule.MapToDto(),
                        $"Processing rule with name '{request.Name}' already exists");
                }
            }
            
            // Update processing rule with existingRule instead of request to preserve unchanged properties
            existingRule.Name = request.Name;
            existingRule.Description = request.Description ?? existingRule.Description;
            existingRule.HighValueThreshold = request.HighValueThreshold;
            existingRule.IsActive = request.IsActive;
            existingRule.UpdatedAt = DateTime.UtcNow;  

            await processingRuleRepository.UpdateAsync(existingRule);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Processing rule '{Name}' updated successfully", existingRule.Name);

            return new Response<ProcessingRuleDto>(true, existingRule.MapToDto(),
                "Processing rule updated successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error updating processing rule with id {ProcessingRuleId}", request.Id);
            return new Response<ProcessingRuleDto>(false, null!, $"Error updating processing rule");
        }
    }

    protected override Response<ProcessingRuleDto> HandleValidationFailure(ValidationResult validationResult)
    {
        logger.LogError("Validation failed for UpdateProcessingRuleCommand: {Errors}", validationResult.Errors);
        return new Response<ProcessingRuleDto>(false, null!, "Validation Failed",
            Result.Fail(validationResult.Errors.Select(x => x.ErrorMessage).ToList()));
    }
}
