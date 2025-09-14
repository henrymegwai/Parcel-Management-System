using MediatR;
using Microsoft.Extensions.Logging;
using Parca.Application.Dtos;
using Parca.Application.Features.ProcessingRule.Queries;
using Parca.Application.Mapper;
using Parca.Application.Models;
using Parca.Persistence.Repositories;

namespace Parca.Application.Features.ProcessingRule.QueryHandlers;

public class GetProcessingRuleByIdQueryHandler(
    IRepository<Domain.Entities.ProcessingRule> processingRuleRepository,
    ILogger<GetProcessingRuleByIdQueryHandler> logger)
    : IRequestHandler<GetProcessingRuleByIdQuery, Response<ProcessingRuleDto>>
{
    public async Task<Response<ProcessingRuleDto>> Handle(GetProcessingRuleByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var processingRule = await processingRuleRepository.GetByIdAsync(request.Id, cancellationToken);
            
            return processingRule == null
                ? new Response<ProcessingRuleDto>(false,
                    null!,
                    $"Processing rule with id '{request.Id}' not found")
                : new Response<ProcessingRuleDto>(true,
                    processingRule.MapToDto(),
                    "Processing rule retrieved successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error retrieving processing rule with id {ProcessingRuleId}", request.Id);
            return new Response<ProcessingRuleDto>(false, null!, $"Error retrieving processing rule");
        }
    }
}

