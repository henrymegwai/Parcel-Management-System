using MediatR;
using Parca.Application.Dtos;
using Parca.Application.Interfaces;
using Parca.Application.Models;

namespace Parca.Application.Features.ProcessingRule.Commands;

public record UpdateProcessingRuleCommand : ICommand<Response<ProcessingRuleDto>>
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
    public decimal HighValueThreshold { get; init; }
    public bool IsActive { get; init; }
}
