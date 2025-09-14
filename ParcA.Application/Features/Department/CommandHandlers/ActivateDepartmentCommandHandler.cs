using Parca.Application.Features.Department.Commands;
using Parca.Application.Interfaces;
using Parca.Application.Models;
using Parca.Persistence.Common;
using Parca.Persistence.Repositories;

namespace Parca.Application.Features.Department.CommandHandlers;

public class ActivateDepartmentCommandHandler(
    IRepository<Domain.Entities.Department> departmentRepository,
    IUnitOfWork unitOfWork) 
    : ICommandHandler<ActivateDepartmentCommand, Response<string>>
{
   public async Task<Response<string>> Handle(ActivateDepartmentCommand request, CancellationToken cancellationToken)
    {
        var department = await departmentRepository.GetByIdAsync(request.Id, cancellationToken);
     
        if (department == null)
            return new Response<string>(false,
                $"Department with id {request.Id} not found",
                $"Department with id {request.Id} not found");

        department.IsActive = true;
        department.UpdatedAt = DateTime.UtcNow;

        await departmentRepository.UpdateAsync(department);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return new Response<string>(true, "Department activated successfully", "Department activated successfully");
    }
}