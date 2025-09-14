using FluentValidation;
using Parca.Application.Features.Department.Commands;

namespace Parca.Application.Features.Department.Validators;

public class UpdateDepartmentCommandValidator : AbstractValidator<UpdateDepartmentCommand>
{
    public UpdateDepartmentCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty()
            .GreaterThan(0).WithMessage("Department Id must be greater than 0.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Department name is required.")
            .MaximumLength(100).WithMessage("Department name must not exceed 100 characters.");
    
       RuleFor(x => x.MinWeight)
            .GreaterThanOrEqualTo(0).WithMessage("MinWeight must be greater than or equal to 0.");

        RuleFor(x => x.MaxWeight)
            .GreaterThanOrEqualTo(x => x.MinWeight).WithMessage("MaxWeight must be greater than or equal to MinWeight.");

        RuleFor(x => x.ProcessingRuleId)
            .GreaterThan(0).WithMessage("ProcessingRuleId must be greater than 0.");
        
        RuleFor(x => x.IsActive)
            .NotNull().WithMessage("IsActive status is required.");
    }
}