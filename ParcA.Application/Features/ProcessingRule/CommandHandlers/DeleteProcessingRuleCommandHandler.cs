using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.Extensions.Logging;
using Parca.Application.Features.ProcessingRule.Commands;
using Parca.Application.Models;
using Parca.Domain.Entities;
using Parca.Persistence.Common;
using Parca.Persistence.Repositories;

namespace Parca.Application.Features.ProcessingRule.CommandHandlers;

public class DeleteProcessingRuleCommandHandler(
    IRepository<Domain.Entities.ProcessingRule> processingRuleRepository,
    IRepository<Domain.Entities.Department> departmentRepository,
    IUnitOfWork unitOfWork,
    ILogger<DeleteProcessingRuleCommandHandler> logger)
    : IRequestHandler<DeleteProcessingRuleCommand, Response<string>>
{
    public async Task<Response<string>> Handle(DeleteProcessingRuleCommand request, CancellationToken cancellationToken)
    {
        try
        {
            // Get existing processing rule
            var existingRule = await processingRuleRepository.GetByIdAsync(request.Id, cancellationToken);
            if (existingRule == null)
            {
                logger.LogWarning("Processing rule with id '{Id}' not found", request.Id);
                return new Response<string>(false, null!, $"Processing rule with id '{request.Id}' not found");
            }

            // Check if any departments are using this processing rule
            var departmentsUsingRule = await departmentRepository.GetAllAsync(
                d => d.ProcessingRuleId == request.Id, null, cancellationToken);

            if (departmentsUsingRule.Any())
            {
                var departmentNames = string.Join(", ", departmentsUsingRule.Select(d => d.Name));
                logger.LogWarning("Cannot delete processing rule '{Name}' as it is used by departments: {Departments}", 
                    existingRule.Name, departmentNames);
                return new Response<string>(false, null!,$"Cannot delete processing rule '{existingRule.Name}' as it is used by departments: {departmentNames}");
            }

            // Delete the processing rule
            await processingRuleRepository.RemoveAsync(existingRule);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Processing rule '{Name}' deleted successfully", existingRule.Name);

            return new Response<string>(true, null!, $"Processing rule '{existingRule.Name}' deleted successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occurred while deleting processing rule with ID {Id}", request.Id);
            return new Response<string>(false, null!, "An error occurred while deleting the processing rule. Please try again.");
        }
    }
}
