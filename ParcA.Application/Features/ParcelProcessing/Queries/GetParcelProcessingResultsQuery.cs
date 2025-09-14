using Parca.Application.Dtos;
using Parca.Application.Interfaces;
using Parca.Application.Models;

namespace Parca.Application.Features.ParcelProcessing.Queries;

public record GetParcelProcessingResultsQuery(GetParcelProcessingResultsRequest Request) 
    : IQuery<Response<PaginatedResult<ParcelProcessingResultDto>>>;
