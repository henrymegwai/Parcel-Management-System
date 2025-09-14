using Microsoft.Extensions.Logging;
using Parca.Application.Dtos;
using Parca.Application.Features.ParcelProcessing.Queries;
using Parca.Application.Models;
using Parca.Persistence.Repositories;
using Parca.Domain.Entities;
using MediatR;
using FluentResults;
using System.Linq.Expressions;

namespace Parca.Application.Features.ParcelProcessing.QueryHandlers;

public class GetParcelProcessingResultsQueryHandler(
    IRepository<ParcelProcessingResult> processingResultRepository,
    IRepository<Container> containerRepository,
    ILogger<GetParcelProcessingResultsQueryHandler> logger)
    : IRequestHandler<GetParcelProcessingResultsQuery, Response<PaginatedResult<ParcelProcessingResultDto>>>
{
    public async Task<Response<PaginatedResult<ParcelProcessingResultDto>>> Handle(
        GetParcelProcessingResultsQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var req = request.Request;

            // Build the filter expression
            var filterExpression = BuildFilterExpression(req);

            var allResults = await processingResultRepository.GetAllAsync(
                filterExpression,
                [
                    x => x.Parcel,
                    x => x.Parcel.Recipient!,
                    x => x.Parcel.Recipient!.Address!
                ],
                cancellationToken);

            // Apply sorting
            var sortedResults = ApplySorting(allResults, req.SortBy, req.SortDirection);

            var paginatedResult =
                await GetPaginatedParcelProcessingResultAsync(sortedResults, req, containerRepository,
                    cancellationToken);

            return new Response<PaginatedResult<ParcelProcessingResultDto>>(true,
                paginatedResult,
                "Parcel processing results retrieved successfully");
        }
        catch (Exception e)
        {
            logger.LogError("An error occurred while retrieving parcel processing results: {Message}", e.Message);
            return new Response<PaginatedResult<ParcelProcessingResultDto>>(false,
                new PaginatedResult<ParcelProcessingResultDto>(),
                "Failed to retrieve parcel processing results",
                Result.Fail(e.Message));
        }
    }

    private static Expression<Func<ParcelProcessingResult, bool>> BuildFilterExpression(
        GetParcelProcessingResultsRequest request)
    {
        return result =>
            (string.IsNullOrEmpty(request.SearchTerm) ||
             result.Parcel.Recipient!.Name.Contains(request.SearchTerm) ||
             result.AssignedDepartment.Contains(request.SearchTerm) ||
             result.ProcessingNotes.Contains(request.SearchTerm)) &&
            (string.IsNullOrEmpty(request.Status) || result.Status == request.Status) &&
            (string.IsNullOrEmpty(request.AssignedDepartment) ||
             result.AssignedDepartment == request.AssignedDepartment) &&
            (!request.FromDate.HasValue || result.ProcessedAt >= request.FromDate.Value) &&
            (!request.ToDate.HasValue || result.ProcessedAt <= request.ToDate.Value);
    }

    private static List<ParcelProcessingResult> ApplySorting(IReadOnlyList<ParcelProcessingResult> results,
        string? sortBy, string? sortDirection)
    {
        var query = results.AsQueryable();

        query = sortBy?.ToLower() switch
        {
            "recipientname" => sortDirection == "asc"
                ? query.OrderBy(x => x.Parcel.Recipient!.Name)
                : query.OrderByDescending(x => x.Parcel.Recipient!.Name),
            "assigneddepartment" => sortDirection == "asc"
                ? query.OrderBy(x => x.AssignedDepartment)
                : query.OrderByDescending(x => x.AssignedDepartment),
            "status" => sortDirection == "asc" ? query.OrderBy(x => x.Status) : query.OrderByDescending(x => x.Status),
            "processedat" => sortDirection == "asc"
                ? query.OrderBy(x => x.ProcessedAt)
                : query.OrderByDescending(x => x.ProcessedAt),
            "weight" => sortDirection == "asc"
                ? query.OrderBy(x => x.Parcel.Weight)
                : query.OrderByDescending(x => x.Parcel.Weight),
            "value" => sortDirection == "asc"
                ? query.OrderBy(x => x.Parcel.Value)
                : query.OrderByDescending(x => x.Parcel.Value),
            _ => query.OrderByDescending(x => x.ProcessedAt)
        };

        return query.ToList();
    }

    private static async Task<PaginatedResult<ParcelProcessingResultDto>> GetPaginatedParcelProcessingResultAsync(
        List<ParcelProcessingResult> sortedResults,
        GetParcelProcessingResultsRequest req,
        IRepository<Container> containerRepository,
        CancellationToken cancellationToken)
    {
        // Apply pagination
        var totalCount = sortedResults.Count;
        var paginatedResults = sortedResults
            .Skip((req.PageNumber - 1) * req.PageSize)
            .Take(req.PageSize)
            .ToList();

        // Get container information
        var containerIds = paginatedResults.Select(x => x.ContainerId).Distinct().ToList();
        var containers = containerIds.Count != 0
            ? await containerRepository.GetAllAsync(x => containerIds.Contains(x.Id), [], cancellationToken)
            : new List<Container>();

        var containerLookup = containers.ToDictionary(x => x.Id, x => x.ContainerId);

        // Map to DTOs
        var resultDtos = paginatedResults.Select(result => new ParcelProcessingResultDto
        {
            Id = result.Id,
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
            Status = result.Status,
            ApprovedAt = result.ApprovedAt,
            ApprovalNotes = result.ApprovalNotes,
            RequiresInsuranceApproval = result.RequiresInsuranceApproval,
            IsSuccess = result.Status != "Failed"
        }).ToList();

        return new PaginatedResult<ParcelProcessingResultDto>
        {
            Items = resultDtos,
            TotalCount = totalCount,
            PageNumber = req.PageNumber,
            PageSize = req.PageSize
        };
    }
}
