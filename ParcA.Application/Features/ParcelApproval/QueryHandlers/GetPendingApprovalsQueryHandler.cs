using Microsoft.Extensions.Logging;
using Parca.Application.Dtos;
using Parca.Application.Features.ParcelApproval.Queries;
using Parca.Application.Models;
using Parca.Persistence.Repositories;
using Parca.Domain.Entities;
using Parca.Application.Interfaces;
using FluentResults;

namespace Parca.Application.Features.ParcelApproval.QueryHandlers;

public class GetPendingApprovalsQueryHandler(
    IRepository<ParcelProcessingResult> processingResultRepository,
    IRepository<Container> containerRepository,
    ILogger<GetPendingApprovalsQueryHandler> logger)
    : IQueryHandler<GetPendingApprovalsQuery, Response<List<PendingApprovalDto>>>
{
    public async Task<Response<List<PendingApprovalDto>>> Handle(GetPendingApprovalsQuery request,
        CancellationToken cancellationToken)
    {
        try
        {
            var pendingApprovals = await GetPendingApprovalsAsync(cancellationToken);

            return new Response<List<PendingApprovalDto>>(true,
                pendingApprovals,
                "Pending approvals retrieved successfully");
        }
        catch (Exception e)
        {
            logger.LogError("An error occurred while retrieving pending approvals: {Message}", e.Message);
            return new Response<List<PendingApprovalDto>>(false,
                [],
                "Failed to retrieve pending approvals",
                FluentResults.Result.Fail(e.Message));
        }
    }
    
    private async Task<List<PendingApprovalDto>> GetPendingApprovalsAsync(CancellationToken cancellationToken)
    {
        var pendingResults = await processingResultRepository.GetAllAsync(
            x => x.Status == "PendingForApproval",
            [
                x => x.Parcel,
                x => x.Parcel.Recipient!,
                x => x.Parcel.Recipient!.Address!
            ],
            cancellationToken);

        var containerIds = pendingResults.Select(x => x.ContainerId).Distinct().ToList();
        var containers = containerIds.Count != 0
            ? await containerRepository.GetAllAsync(x => containerIds.Contains(x.Id), [], cancellationToken)
            : new List<Container>();

        var containerLookup = containers.ToDictionary(x => x.Id, x => x.ContainerId);

        return (pendingResults).Select(result => new PendingApprovalDto
        {
            ParcelProcessingResultId = result.Id,
            ParcelId = result.ParcelId,
            ContainerId = result.ContainerId,
            ContainerIdString = containerLookup.GetValueOrDefault(result.ContainerId, "Unknown"),
            RecipientName = result.Parcel?.Recipient?.Name ?? "Unknown",
            Address = result.Parcel?.Recipient?.Address != null
                ? $"{result.Parcel.Recipient.Address.Street} {result.Parcel.Recipient.Address.HouseNumber}, " +
                  $"{result.Parcel.Recipient.Address.PostalCode} {result.Parcel.Recipient.Address.City}"
                : "Address not available",
            Weight = result.Parcel?.Weight ?? 0,
            Value = result.Parcel?.Value ?? 0,
            AssignedDepartment = result.AssignedDepartment,
            ProcessingNotes = result.ProcessingNotes,
            ProcessedAt = result.ProcessedAt,
            Status = result.Status
        }).ToList();
    }
}
