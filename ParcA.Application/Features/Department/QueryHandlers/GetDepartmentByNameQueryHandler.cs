using MediatR;
using Parca.Application.Dtos;
using Parca.Application.Features.Department.Queries;
using Parca.Application.Mapper;
using Parca.Application.Models;
using Parca.Persistence.Repositories;

namespace Parca.Application.Features.Department.QueryHandlers;

public record GetDepartmentByNameQueryHandler : IRequestHandler<GetDepartmentByNameQuery, Response<DepartmentDto?>>
{
    private readonly IRepository<Domain.Entities.Department> _departmentRepository;

    public GetDepartmentByNameQueryHandler(IRepository<Domain.Entities.Department> departmentRepository)
    {
        _departmentRepository = departmentRepository;
    }

    public async Task<Response<DepartmentDto?>> Handle(GetDepartmentByNameQuery request, CancellationToken cancellationToken)
    {
        var department 
            = await _departmentRepository.FirstOrDefaultAsync(dept => dept.Name == request.Name, cancellationToken);
        
        return (department is null
            ? new Response<DepartmentDto>(false,
                null!,
                $"Department was not found")
            : new Response<DepartmentDto>(true,
                department.MapToDto(),
                "Department retrieved successfully"))!;
    }
}

