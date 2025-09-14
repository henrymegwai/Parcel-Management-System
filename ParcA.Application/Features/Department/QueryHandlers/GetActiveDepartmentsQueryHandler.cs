using MediatR;
using Parca.Application.Dtos;
using Parca.Application.Features.Department.Queries;
using Parca.Application.Mapper;
using Parca.Application.Models;
using Parca.Persistence.Repositories;

namespace Parca.Application.Features.Department.QueryHandlers;

public record GetActiveDepartmentsQueryHandler : IRequestHandler<GetActiveDepartmentsQuery, Response<List<DepartmentDto>>>
{
    private readonly IRepository<Domain.Entities.Department> _departmentRepository;

    public GetActiveDepartmentsQueryHandler(IRepository<Domain.Entities.Department> departmentRepository)
    {
        _departmentRepository = departmentRepository;
    }

    public async Task<Response<List<DepartmentDto>>> Handle(GetActiveDepartmentsQuery request, CancellationToken cancellationToken)
    {
        var departments 
            = await _departmentRepository.GetAllAsync(dept => dept.IsActive, 
                [x =>x.ProcessingRule], cancellationToken);

        return new Response<List<DepartmentDto>>(true,
            departments.Select(dept => dept.MapToDto())
                .ToList(),
            "Customer retrieved successfully");
    }
}

