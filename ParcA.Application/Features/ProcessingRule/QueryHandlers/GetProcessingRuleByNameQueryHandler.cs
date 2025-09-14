using MediatR;
using Microsoft.Extensions.Logging;
using Parca.Application.Dtos;
using Parca.Application.Features.ProcessingRule.Queries;
using Parca.Application.Mapper;
using Parca.Application.Models;
using Parca.Persistence.Repositories;

namespace Parca.Application.Features.ProcessingRule.QueryHandlers;

public class GetProcessingRuleByNameQueryHandler(
    IRepository<Domain.Entities.ProcessingRule> processingRuleRepository,
    ILogger<GetProcessingRuleByNameQueryHandler> logger)
    : IRequestHandler<GetProcessingRuleByNameQuery, Response<ProcessingRuleDto>>
{
    public async Task<Response<ProcessingRuleDto>> Handle(GetProcessingRuleByNameQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var processingRule = await processingRuleRepository.FirstOrDefaultAsync(
                pr => pr.Name.Equals(request.Name, StringComparison.CurrentCultureIgnoreCase), cancellationToken);
            
            return processingRule == null
                ? new Response<ProcessingRuleDto>(false,
                    null!,
                    $"Processing rule with name '{request.Name}' not found")
                : new Response<ProcessingRuleDto>(true,
                    processingRule.MapToDto(),
                    "Processing rule retrieved successfully");
        }
        catch (Exception ex)
        {
            logger.LogError("An error occurred while retrieving the processing rule: {Message}", ex.Message);
            return new Response<ProcessingRuleDto>(false, null!, $"Error retrieving processing rule");
        }
    }
}

