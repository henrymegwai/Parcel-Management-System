using System;
using System.Collections.Generic;

namespace Parca.Application.Dtos;

public class ProcessContainerResponse
{
    public string ContainerId { get; init; } = string.Empty;
    public DateTime ShippingDate { get; init; }
    public List<ParcelProcessingResultDto> ProcessingResults { get; init; } = [];
    public ProcessingSummaryDto Summary { get; init; } = new();
}

