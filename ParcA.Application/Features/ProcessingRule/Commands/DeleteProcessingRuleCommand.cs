using MediatR;
using Parca.Application.Models;

namespace Parca.Application.Features.ProcessingRule.Commands;

public record DeleteProcessingRuleCommand : IRequest<Response<string>>
{
    public int Id { get; set; }
}
