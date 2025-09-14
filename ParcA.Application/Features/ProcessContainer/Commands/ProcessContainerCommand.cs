using MediatR;
using Parca.Application.Dtos;
using Parca.Application.Interfaces;
using Parca.Application.Models;

namespace Parca.Application.Features.ProcessContainer.Commands;

public record ProcessContainerCommand : ICommand<Response<ProcessContainerResponse>>
{
    public string XmlContent { get; init; } = string.Empty;
    public int ProcessingRuleName { get; init; }
}