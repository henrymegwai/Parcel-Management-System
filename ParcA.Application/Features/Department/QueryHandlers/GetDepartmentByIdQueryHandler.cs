using MediatR;
using Parca.Application.Dtos;
using Parca.Application.Features.Department.Queries;
using Parca.Application.Mapper;
using Parca.Application.Models;
using Parca.Persistence.Repositories;

namespace Parca.Application.Features.Department.QueryHandlers;

public record GetDepartmentByIdQueryHandler : IRequestHandler<GetDepartmentByIdQuery, Response<DepartmentDto?>>
{
    private readonly IRepository<Domain.Entities.Department> _departmentRepository;

    public GetDepartmentByIdQueryHandler(IRepository<Domain.Entities.Department> departmentRepository)
    {
        _departmentRepository = departmentRepository;
    }

    public async Task<Response<DepartmentDto?>> Handle(GetDepartmentByIdQuery request, CancellationToken cancellationToken)
    {
        var department = await _departmentRepository.GetByIdAsync(request.Id, cancellationToken);
        
        return (department is null
            ? new Response<DepartmentDto>(false,
                null!,
                $"Department with Id {request.Id} not found")
            : new Response<DepartmentDto>(true,
                department.MapToDto(),
                "Department retrieved successfully"))!;
    }
}