using Microsoft.Extensions.Logging;
using Parca.Application.Abstractions;
using Parca.Application.Common;
using Parca.Application.Features.ParcelApproval.Commands;
using Parca.Application.Models;
using Parca.Persistence.Common;
using Parca.Persistence.Repositories;
using Parca.Domain.Entities;
using FluentResults;

namespace Parca.Application.Features.ParcelApproval.CommandHandlers;

public class ApproveParcelCommandHandler(
    IRepository<ParcelProcessingResult> processingResultRepository,
    IUnitOfWork unitOfWork,
    ILogger<ApproveParcelCommandHandler> logger)
    : BaseCommandHandler<ApproveParcelCommand, Response<bool>>(null, logger)
{
    protected override async Task<Response<bool>> HandleCommandAsync(ApproveParcelCommand request, CancellationToken cancellationToken)
    {
        try
        {
            // Get the processing result
            var processingResult = await processingResultRepository.GetAsync(
                x => x.Id == request.Request.ParcelProcessingResultId && x.Status == "PendingForApproval",
                [x => x.Parcel],
                cancellationToken);

            if (processingResult == null)
            {
                return new Response<bool>(false, false, "Parcel not found or not pending approval");
            }

            // Update the status and approval details
            processingResult.Status = request.Request.IsApproved ? "Approved" : "Rejected";
            processingResult.ApprovedAt = DateTime.UtcNow;
            processingResult.ApprovalNotes = request.Request.ApprovalNotes;

            await processingResultRepository.UpdateAsync(processingResult);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            var action = request.Request.IsApproved ? "approved" : "rejected";
            return new Response<bool>(true, true, $"Parcel successfully {action}");
        }
        catch (Exception e)
        {
            logger.LogError("An error occurred while approving parcel: {Message}", e.Message);
            return new Response<bool>(false, false, "Failed to process approval", Result.Fail(e.Message));
        }
    }

    protected override Response<bool> HandleValidationFailure(FluentValidation.Results.ValidationResult validationResult)
    {
        logger.LogError("{ValidationFailed}: {ValidationResultErrors}", Errors.ValidationFailed, validationResult.Errors);
        return new Response<bool>(false, false, "Validation Failed",
            Result.Fail(validationResult.Errors.Select(x => x.ErrorMessage).ToList()));
    }
}
