using System.Collections.Generic;
using MediatR;
using Parca.Application.Dtos;
using Parca.Application.Models;

namespace Parca.Application.Features.Department.Queries;

public record GetDepartmentsByProcessingRuleQuery : IRequest<Response<List<DepartmentDto>>>
{
    public int ProcessingRuleId { get; init; }
}



