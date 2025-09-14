using FluentValidation;
using Parca.Application.Features.ProcessContainer.Commands;

namespace Parca.Application.Features.ProcessContainer.Validators;

public class ProcessContainerCommandValidator : AbstractValidator<ProcessContainerCommand>
{
    public ProcessContainerCommandValidator()
    {
        RuleFor(x => x.XmlContent)
            .NotEmpty()
            .WithMessage("XML content is required");

        RuleFor(x => x.XmlContent)
            .Must(IsValidXmlContent)
            .WithMessage("XML content must be valid XML format");

        RuleFor(x => x.XmlContent)
            .Must(ContainsContainerElement)
            .WithMessage("XML content must contain a valid Container element");

        RuleFor(x => x.XmlContent)
            .Must(ContainsParcelsElement)
            .WithMessage("XML content must contain a parcels element");
    }

    private static bool IsValidXmlContent(string xmlContent)
    {
        if (string.IsNullOrWhiteSpace(xmlContent))
            return false;

        try
        {
            // Basic XML validation - check if it starts with XML declaration or root element
            var trimmedContent = xmlContent.Trim();
            return trimmedContent.StartsWith("<?xml") || trimmedContent.StartsWith("<");
        }
        catch
        {
            return false;
        }
    }

    private static bool ContainsContainerElement(string xmlContent)
    {
        if (string.IsNullOrWhiteSpace(xmlContent))
            return false;

        try
        {
            var trimmedContent = xmlContent.Trim();
            return trimmedContent.Contains("<Container") || trimmedContent.Contains("<container");
        }
        catch
        {
            return false;
        }
    }

    private static bool ContainsParcelsElement(string xmlContent)
    {
        if (string.IsNullOrWhiteSpace(xmlContent))
            return false;

        try
        {
            var trimmedContent = xmlContent.Trim();
            return trimmedContent.Contains("<parcels") || trimmedContent.Contains("<Parcels");
        }
        catch
        {
            return false;
        }
    }
}
