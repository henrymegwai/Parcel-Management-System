using MediatR;
using Parca.Application.Dtos;
using Parca.Application.Features.Department.Queries;
using Parca.Application.Mapper;
using Parca.Application.Models;
using Parca.Persistence.Repositories;

namespace Parca.Application.Features.Department.QueryHandlers;

public record GetAllDepartmentsQueryHandler : IRequestHandler<GetAllDepartmentsQuery, Response<DepartmentSummaryDto>>
{
    private readonly IRepository<Domain.Entities.Department> _departmentRepository;

    public GetAllDepartmentsQueryHandler(IRepository<Domain.Entities.Department> departmentRepository)
    {
        _departmentRepository = departmentRepository;
    }

    public async Task<Response<DepartmentSummaryDto>> Handle(GetAllDepartmentsQuery request, CancellationToken cancellationToken)
    {
        var departments = await _departmentRepository.GetAllAsync(null, [], cancellationToken);
        
        var departmentDtos = departments.Select(dept => dept.MapToDto()).ToList();

        var summary = new DepartmentSummaryDto
        {
            TotalDepartments = departmentDtos.Count,
            ActiveDepartments = departmentDtos.Count(d => d.IsActive),
            InactiveDepartments = departmentDtos.Count(d => !d.IsActive),
            Departments = departmentDtos
        };
        return new Response<DepartmentSummaryDto>(true, summary, "Department summary retrieved successfully");
    }
}

