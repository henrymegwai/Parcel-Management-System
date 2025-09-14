using MediatR;
using Parca.Application.Dtos;
using Parca.Application.Features.Department.Queries;
using Parca.Application.Mapper;
using Parca.Application.Models;
using Parca.Persistence.Repositories;

namespace Parca.Application.Features.Department.QueryHandlers;

public class GetDepartmentsByProcessingRuleQueryHandler(IRepository<Domain.Entities.Department> departmentRepository)
    : IRequestHandler<GetDepartmentsByProcessingRuleQuery, Response<List<DepartmentDto>>>
{
    public async Task<Response<List<DepartmentDto>> >Handle(GetDepartmentsByProcessingRuleQuery request,
        CancellationToken cancellationToken)
    {
        var departments 
            = await departmentRepository.GetAllAsync(dept => dept.ProcessingRuleId == request.ProcessingRuleId,
                [x =>x.ProcessingRule],
                cancellationToken);

        return new Response<List<DepartmentDto>>(true, 
            departments.Select(dept => dept.MapToDto()).ToList(),
            "Departments retrieved successfully");
    }
}

