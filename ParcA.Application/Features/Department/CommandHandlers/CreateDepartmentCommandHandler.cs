using FluentResults;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.Extensions.Logging;
using Parca.Application.Abstractions;
using Parca.Application.Common;
using Parca.Application.Dtos;
using Parca.Application.Features.Department.Commands;
using Parca.Application.Mapper;
using Parca.Application.Models;
using Parca.Persistence.Common;
using Parca.Persistence.Repositories;

namespace Parca.Application.Features.Department.CommandHandlers;

public class CreateDepartmentCommandHandler(IRepository<Domain.Entities.Department> departmentRepository,
    IUnitOfWork unitOfWork,
    IValidator<CreateDepartmentCommand> validator, ILogger<CreateDepartmentCommandHandler> logger)
    : BaseCommandHandler<CreateDepartmentCommand, Response<DepartmentDto>>(validator, logger)
{
    protected override async Task<Response<DepartmentDto>> HandleCommandAsync(CreateDepartmentCommand request, CancellationToken cancellationToken)
    {
        
        // Validate that the department name is unique within the processing rule
        var existingDepartment =
            await departmentRepository.FirstOrDefaultAsync(dept => dept.Name == request.Name, cancellationToken);
        
        if (existingDepartment != null)
            return new Response<DepartmentDto>(false, existingDepartment.MapToDto(), $"Department with name '{request.Name}' already exists");

        // Validate weight ranges
        var overlappingDepartments = await departmentRepository.FirstOrDefaultAsync(dept => 
            dept.ProcessingRuleId == request.ProcessingRuleId && 
            dept.IsActive &&
            ((dept.MinWeight <= request.MinWeight && dept.MaxWeight > request.MinWeight) ||
             (dept.MinWeight < request.MaxWeight && dept.MaxWeight >= request.MaxWeight) ||
             (dept.MinWeight >= request.MinWeight && dept.MaxWeight <= request.MaxWeight)), cancellationToken);

        if (overlappingDepartments != null)
            return new Response<DepartmentDto>(false, overlappingDepartments.MapToDto(), $"Department weight range overlaps with existing department");
        
        
        var departmentCreated = await departmentRepository.AddAsync(
            new Domain.Entities.Department
        {
            Name = request.Name,
            MinWeight = request.MinWeight,
            MaxWeight = request.MaxWeight,
            ProcessingRuleId = request.ProcessingRuleId,
            IsActive = request.IsActive
        }, cancellationToken);
        
        await unitOfWork.SaveChangesAsync(cancellationToken);
        
        return new Response<DepartmentDto>(true, departmentCreated.MapToDto(), "Department updated successfully");
    }
    
    protected override Response<DepartmentDto> HandleValidationFailure(ValidationResult validationResult)
    {
        logger.LogError("{ValidationFailed}: {ValidationResultErrors}", Errors.ValidationFailed, validationResult.Errors);
        return new Response<DepartmentDto>(false, null!, "Validation Failed",
            Result.Fail(validationResult.Errors.Select(x => x.ErrorMessage).ToList()));
    }
}
