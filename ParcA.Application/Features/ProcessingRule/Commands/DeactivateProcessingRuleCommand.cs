using MediatR;
using Parca.Application.Dtos;
using Parca.Application.Models;

namespace Parca.Application.Features.ProcessingRule.Commands;

public record DeactivateProcessingRuleCommand : IRequest<Response<ProcessingRuleDto>>
{
    public int Id { get; set; }
}