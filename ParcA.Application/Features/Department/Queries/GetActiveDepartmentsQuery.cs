using MediatR;
using Parca.Application.Dtos;
using Parca.Application.Models;

namespace Parca.Application.Features.Department.Queries;

public record GetActiveDepartmentsQuery : IRequest<Response<List<DepartmentDto>>>;



