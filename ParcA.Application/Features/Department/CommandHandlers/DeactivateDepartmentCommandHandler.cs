using Parca.Application.Features.Department.Commands;
using Parca.Application.Interfaces;
using Parca.Application.Models;
using Parca.Persistence.Common;
using Parca.Persistence.Repositories;

namespace Parca.Application.Features.Department.CommandHandlers;

public class DeactivateDepartmentCommandHandler(
    IRepository<Domain.Entities.Department> departmentRepository,
    IUnitOfWork unitOfWork) : 
    ICommandHandler<DeactivateDepartmentCommand, Response<string>>
{
    public async Task<Response<string>> Handle(DeactivateDepartmentCommand request, CancellationToken cancellationToken)
    {
        var department = await departmentRepository.GetByIdAsync(request.Id,cancellationToken);
        
        if (department == null)
            return new Response<string>(false,
                $"Department with id {request.Id} not found",
                $"Department with id {request.Id} not found");

        department.IsActive = false;
        department.UpdatedAt = DateTime.UtcNow;

        await departmentRepository.UpdateAsync(department);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return new Response<string>(true, "Department deactivated successfully", "Department deactivated successfully");
    }
}