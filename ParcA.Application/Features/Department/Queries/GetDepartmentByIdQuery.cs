using MediatR;
using Parca.Application.Dtos;
using Parca.Application.Models;

namespace Parca.Application.Features.Department.Queries;

public record GetDepartmentByIdQuery : IRequest<Response<DepartmentDto?>>
{
    public int Id { get; init; }
}



