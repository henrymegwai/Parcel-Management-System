using FluentResults;
using Parca.Application.Dtos;
using Parca.Application.Features.ProcessContainer.Commands;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.Extensions.Logging;
using Parca.Application.Abstractions;
using Parca.Application.Common;
using Parca.Application.Models;
using Parca.Domain.Entities;
using Parca.Infrastructure.Services;

namespace Parca.Application.Features.ProcessContainer.CommandHandlers;

public class ProcessContainerCommandHandler(
    IParcelProcessingService parcelProcessingService,
    IXmlParserService xmlParserService,
    IValidator<ProcessContainerCommand> validator,
    ILogger<ProcessContainerCommandHandler> logger)
    : BaseCommandHandler<ProcessContainerCommand, Response<ProcessContainerResponse>>(validator, logger)
{
    protected override async Task<Response<ProcessContainerResponse>> HandleCommandAsync(ProcessContainerCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            // Parse the XML content
            var container = await xmlParserService.ParseContainerXmlAsync(request.XmlContent);

            // Process the parcels
            var processingResults
                = await parcelProcessingService.ProcessParcelsAsync(container, request.ProcessingRuleName, cancellationToken);

            var processContainerResponse = CreateProcessContainerResponse(container, processingResults);

            return new Response<ProcessContainerResponse>(true, processContainerResponse,
                "Container processed successfully");
        }
        catch (Exception e)
        {
            logger.LogError("An error occurred while processing the container: {Message}", e.Message);
            return new Response<ProcessContainerResponse>(false, null!,
                "Container processing failed", Result.Fail(e.Message));
        }
    }
    
    protected override Response<ProcessContainerResponse> HandleValidationFailure(ValidationResult validationResult)
    {
        logger.LogError("{ValidationFailed}: {ValidationResultErrors}", Errors.ValidationFailed, validationResult.Errors);
        return new Response<ProcessContainerResponse>(false, null!, "Validation Failed",
            Result.Fail(validationResult.Errors.Select(x => x.ErrorMessage).ToList()));
    }
    
    private static ProcessContainerResponse CreateProcessContainerResponse(Container container,
        List<ParcelProcessingResult> processingResults)
    {
        var resultDtos = processingResults.Select(result => new ParcelProcessingResultDto
        {
            ParcelId = result.ParcelId,
            RecipientName = result.Parcel.Recipient?.Name ?? "Unknown",
            Address = result.Parcel.Recipient?.Address != null
                ? $"{result.Parcel.Recipient.Address.Street} {result.Parcel.Recipient.Address.HouseNumber}, {result.Parcel.Recipient.Address.PostalCode} {result.Parcel.Recipient.Address.City}"
                : "Address not available",
            Weight = result.Parcel.Weight,
            Value = result.Parcel.Value,
            AssignedDepartment = result.AssignedDepartment,
            RequiresInsuranceApproval = result.RequiresInsuranceApproval,
            ProcessingNotes = result.ProcessingNotes,
            Status = result.Status,
            ApprovedAt = result.ApprovedAt,
            ApprovalNotes = result.ApprovalNotes,
            IsSuccess = result.Status != "Failed"
        }).ToList();

        var summary = new ProcessingSummaryDto
        {
            TotalParcels = processingResults.Count,
            MailDepartmentCount = processingResults.Count(r => r.AssignedDepartment == "Mail"),
            RegularDepartmentCount = processingResults.Count(r => r.AssignedDepartment == "Regular"),
            HeavyDepartmentCount = processingResults.Count(r => r.AssignedDepartment == "Heavy"),
            InsuranceApprovalRequiredCount = processingResults.Count(r => r.RequiresInsuranceApproval),
            TotalValue = processingResults.Sum(r => r.Parcel.Value),
            TotalWeight = processingResults.Sum(r => r.Parcel.Weight)
        };

        return new ProcessContainerResponse
        {
            ContainerId = container.ContainerId,
            ShippingDate = container.ShippingDate,
            ProcessingResults = resultDtos,
            Summary = summary
        };
    }
}