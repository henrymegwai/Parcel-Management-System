using MediatR;
using Parca.Application.Dtos;
using Parca.Application.Models;

namespace Parca.Application.Features.Department.Queries;

public record GetDepartmentByNameQuery : IRequest<Response<DepartmentDto?>>
{
    public string Name { get; init; } = string.Empty;
}



