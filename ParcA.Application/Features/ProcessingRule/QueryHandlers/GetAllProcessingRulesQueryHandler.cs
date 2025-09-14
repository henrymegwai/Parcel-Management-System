using MediatR;
using Microsoft.Extensions.Logging;
using Parca.Application.Dtos;
using Parca.Application.Features.ProcessingRule.Queries;
using Parca.Application.Mapper;
using Parca.Application.Models;
using Parca.Persistence.Repositories;

namespace Parca.Application.Features.ProcessingRule.QueryHandlers;

public class GetAllProcessingRulesQueryHandler(
    IRepository<Domain.Entities.ProcessingRule> processingRuleRepository,
    ILogger<GetAllProcessingRulesQueryHandler> logger)
    : IRequestHandler<GetAllProcessingRulesQuery, Response<List<ProcessingRuleDto>>>
{
    public async Task<Response<List<ProcessingRuleDto>>> Handle(GetAllProcessingRulesQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var processingRules = await processingRuleRepository.GetAllAsync(null, null, cancellationToken);
            var processingRuleDtos = processingRules.Select(pr => pr.MapToDto()).ToList();

            return new Response<List<ProcessingRuleDto>>(true, processingRuleDtos, "Processing rules retrieved successfully");
        }
        catch (Exception ex)
        {
            logger.LogError("An error occurred while retrieving processing rules: {Message}", ex.Message);
            return new Response<List<ProcessingRuleDto>>(false,null!, $"Error retrieving processing rules");
        }
    }
}

