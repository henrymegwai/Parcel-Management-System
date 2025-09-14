using Parca.Application.Features.Department.Commands;
using Parca.Application.Interfaces;
using Parca.Application.Models;
using Parca.Persistence.Common;
using Parca.Persistence.Repositories;

namespace Parca.Application.Features.Department.CommandHandlers;

public class DeleteDepartmentCommandHandler(IRepository<Domain.Entities.Department> departmentRepository,
    IUnitOfWork unitOfWork)
    : ICommandHandler<DeleteDepartmentCommand, Response<string>>
{
    public async Task<Response<string>> Handle(DeleteDepartmentCommand request, CancellationToken cancellationToken)
    {
        var department = await departmentRepository.GetByIdAsync(request.Id, cancellationToken);
        if (department == null)
            return new Response<string>(false,
                $"Department with id {request.Id} not found",
                $"Department with id {request.Id} not found");

        await departmentRepository.RemoveAsync(department);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return new Response<string>(true, "Department deleted successfully", "Department deleted successfully");
    }
}