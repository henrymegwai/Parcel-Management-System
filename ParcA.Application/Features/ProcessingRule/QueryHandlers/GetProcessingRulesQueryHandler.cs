using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Parca.Application.Dtos;
using Parca.Application.Features.ProcessingRule.Queries;
using Parca.Application.Mapper;
using Parca.Application.Models;
using Parca.Persistence.Repositories;

namespace Parca.Application.QueryHandlers;

public class GetProcessingRulesQueryHandler(IRepository<Domain.Entities.ProcessingRule> processingRuleRepository)
    : IRequestHandler<GetProcessingRulesQuery, Response<List<ProcessingRuleDto>>>
{
    public async Task<Response<List<ProcessingRuleDto>>> Handle(GetProcessingRulesQuery request, CancellationToken cancellationToken)
    {
        var rules = await processingRuleRepository.GetAllAsync(null, null, cancellationToken);
        
        return new Response<List<ProcessingRuleDto>>(true,
            rules.Select(x => x.MapToDto())
                .ToList(),
            "Processing rules retrieved successfully");
    }
}
