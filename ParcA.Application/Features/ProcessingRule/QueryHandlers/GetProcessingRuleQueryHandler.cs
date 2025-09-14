using MediatR;
using Parca.Application.Dtos;
using Parca.Application.Features.ProcessingRule.Queries;
using Parca.Application.Mapper;
using Parca.Application.Models;
using Parca.Persistence.Repositories;

namespace Parca.Application.Features.ProcessingRule.QueryHandlers;

public class GetProcessingRuleQueryHandler(IRepository<Domain.Entities.ProcessingRule> processingRuleRepository)
    : IRequestHandler<GetProcessingRuleQuery, Response<ProcessingRuleDto?>>
{
    public async Task<Response<ProcessingRuleDto?>> Handle(GetProcessingRuleQuery request,
        CancellationToken cancellationToken)
    {
        var rule = await processingRuleRepository.FirstOrDefaultAsync(
            r => r.Name.ToLower() == request.RuleName.ToLower(), cancellationToken);

        return new Response<ProcessingRuleDto?>(true, rule?.MapToDto(), "Processing rule retrieved successfully");
    }
}