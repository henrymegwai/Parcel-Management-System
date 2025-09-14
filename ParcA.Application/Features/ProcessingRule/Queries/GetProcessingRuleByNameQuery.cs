using MediatR;
using Parca.Application.Dtos;
using Parca.Application.Models;

namespace Parca.Application.Features.ProcessingRule.Queries;

public record GetProcessingRuleByNameQuery : IRequest<Response<ProcessingRuleDto>>
{
    public string Name { get; init; } = null!;
}
