using MediatR;
using Parca.Application.Dtos;
using Parca.Application.Interfaces;
using Parca.Application.Models;

namespace Parca.Application.Features.Department.Commands;

public record UpdateDepartmentCommand : ICommand<Response<DepartmentDto>>
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public decimal MinWeight { get; init; }
    public decimal MaxWeight { get; init; }
    public int ProcessingRuleId { get; init; }
    public bool IsActive { get; init; }
}
