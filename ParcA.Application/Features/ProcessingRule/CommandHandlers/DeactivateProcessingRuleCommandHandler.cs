using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.Extensions.Logging;
using Parca.Application.Dtos;
using Parca.Application.Features.ProcessingRule.Commands;
using Parca.Application.Mapper;
using Parca.Application.Models;
using Parca.Domain.Entities;
using Parca.Persistence.Common;
using Parca.Persistence.Repositories;

namespace Parca.Application.Features.ProcessingRule.CommandHandlers;

public class DeactivateProcessingRuleCommandHandler(
    IRepository<Domain.Entities.ProcessingRule> processingRuleRepository,
    IUnitOfWork unitOfWork,
    ILogger<DeactivateProcessingRuleCommandHandler> logger)
    : IRequestHandler<DeactivateProcessingRuleCommand, Response<ProcessingRuleDto>>
{
    public async Task<Response<ProcessingRuleDto>> Handle(DeactivateProcessingRuleCommand request, CancellationToken cancellationToken)
    {
        try
        {
            // Get existing processing rule
            var existingRule = await processingRuleRepository.GetByIdAsync(request.Id, cancellationToken);
            if (existingRule == null)
            {
                logger.LogWarning("Processing rule with id '{Id}' not found", request.Id);
                return new Response<ProcessingRuleDto>(false, null!,$"Processing rule with id '{request.Id}' not found");
            }

            // Deactivate the processing rule
            existingRule.IsActive = false;
            existingRule.UpdatedAt = DateTime.UtcNow;

            await processingRuleRepository.UpdateAsync(existingRule);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Processing rule '{Name}' deactivated successfully", existingRule.Name);

            return new Response<ProcessingRuleDto>(true, existingRule.MapToDto(), $"Processing rule '{existingRule.Name}' deactivated successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occurred while deactivating processing rule with ID {Id}", request.Id);
            return new Response<ProcessingRuleDto>(false,
                null!,
                "An error occurred while deactivating the processing rule. Please try again.");
        }
    }
}
