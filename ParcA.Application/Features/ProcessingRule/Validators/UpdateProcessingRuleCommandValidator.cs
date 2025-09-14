using FluentValidation;
using Parca.Application.Features.ProcessingRule.Commands;

namespace Parca.Application.Features.ProcessingRule.Validators;

public class UpdateProcessingRuleCommandValidator : AbstractValidator<UpdateProcessingRuleCommand>
{
    public UpdateProcessingRuleCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Id must be greater than 0");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(100).WithMessage("Name cannot exceed 100 characters")
            .Matches("^[a-zA-Z0-9\\s\\-_]+$").WithMessage("Name can only contain letters, numbers, spaces, hyphens, and underscores");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Description cannot exceed 500 characters")
            .When(x => !string.IsNullOrEmpty(x.Description));

        RuleFor(x => x.HighValueThreshold)
            .GreaterThanOrEqualTo(0).WithMessage("High value threshold must be greater than or equal to 0")
            .LessThanOrEqualTo(1000000).WithMessage("High value threshold cannot exceed 1,000,000");
    }
}
