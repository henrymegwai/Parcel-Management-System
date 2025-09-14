using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentResults;
using FluentValidation;
using MediatR;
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

public class UpdateDepartmentCommandHandler(
    IValidator<UpdateDepartmentCommand> validator,
    ILogger<UpdateDepartmentCommandHandler> logger,
    IRepository<Domain.Entities.Department> departmentRepository,
    IUnitOfWork unitOfWork)
    : BaseCommandHandler<UpdateDepartmentCommand, Response<DepartmentDto>>(validator, logger)
{
    protected override async Task<Response<DepartmentDto>> HandleCommandAsync(UpdateDepartmentCommand request, CancellationToken cancellationToken)
    {
        var existingDepartment = await departmentRepository.GetByIdAsync(request.Id, cancellationToken);
        if (existingDepartment == null)
            return new Response<DepartmentDto>(false, null!, $"Department with id '{request.Id}' not found");

        return await UpdateDepartmentPropertiesAndValidateAsync(existingDepartment, request, cancellationToken);
    }
    
    protected override Response<DepartmentDto> HandleValidationFailure(FluentValidation.Results.ValidationResult validationResult)
    {
        logger.LogError("{ValidationFailed}: {ValidationResultErrors}", Errors.ValidationFailed, validationResult.Errors);
        return new Response<DepartmentDto>(false, null!, "Validation Failed",
            Result.Fail(validationResult.Errors.Select(x => x.ErrorMessage).ToList()));
    }
    
    private async Task<Response<DepartmentDto>> UpdateDepartmentPropertiesAndValidateAsync(
        Domain.Entities.Department existingDepartment,
        UpdateDepartmentCommand request,
        CancellationToken cancellationToken)
    {
        // Update department properties
        existingDepartment.Name = request.Name;
        existingDepartment.MinWeight = request.MinWeight;
        existingDepartment.MaxWeight = request.MaxWeight;
        existingDepartment.ProcessingRuleId = request.ProcessingRuleId;
        existingDepartment.IsActive = request.IsActive;
        existingDepartment.UpdatedAt = DateTime.UtcNow;

        // Check for name conflicts (excluding current department)
        var existingWithName = await departmentRepository.FirstOrDefaultAsync(dept =>
            dept.Name == request.Name && dept.Id != request.Id, cancellationToken);

        if (existingWithName != null)
            return new Response<DepartmentDto>(false, null!, $"Department with name '{request.Name}' already exists");

        // Validate weight ranges (excluding current department)
        var overlappingDepartments = await departmentRepository.FirstOrDefaultAsync(dept =>
            dept.ProcessingRuleId == request.ProcessingRuleId &&
            dept.Id != request.Id &&
            dept.IsActive &&
            ((dept.MinWeight <= request.MinWeight && dept.MaxWeight > request.MinWeight) ||
             (dept.MinWeight < request.MaxWeight && dept.MaxWeight >= request.MaxWeight) ||
             (dept.MinWeight >= request.MinWeight && dept.MaxWeight <= request.MaxWeight)), cancellationToken);

        if (overlappingDepartments != null)
            return new Response<DepartmentDto>(false, null!,
                $"Department weight range overlaps with existing departments");

        await departmentRepository.UpdateAsync(existingDepartment);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new Response<DepartmentDto>(true, existingDepartment.MapToDto(), "Department updated successfully");
    }
}
