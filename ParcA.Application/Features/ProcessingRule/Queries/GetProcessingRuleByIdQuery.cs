using MediatR;
using Parca.Application.Dtos;
using Parca.Application.Models;

namespace Parca.Application.Features.ProcessingRule.Queries;

public record GetProcessingRuleByIdQuery : IRequest<Response<ProcessingRuleDto>>
{
    public int Id { get; set; }
}
