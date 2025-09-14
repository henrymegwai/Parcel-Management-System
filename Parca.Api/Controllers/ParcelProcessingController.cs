using MediatR;
using Microsoft.AspNetCore.Mvc;
using Parca.Application.Dtos;
using Parca.Application.Features.ProcessContainer.Commands;
using Parca.Application.Features.ParcelProcessing.Queries;
using FluentValidation;
using Parca.Api.Contracts;
using Parca.Application.Features.ProcessingRule.Queries;
using Parca.Application.Models;

namespace Parca.Api.Controllers;

[ApiController]
[Route("api/parcelprocessing")]
public class ParcelProcessingController(
    IMediator mediator, ILogger<ParcelProcessingController> logger) : ControllerBase
{
    /// <summary>
    /// Process a container of parcels from uploaded XML file
    /// </summary>
    /// <param name="request">The container processing request with XML file</param>
    /// <returns>Processing results for all parcels in the container</returns>
    [HttpPost("process-container")]
    [ProducesResponseType(typeof(ProcessContainerResponse), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(500)]
    public async Task<ActionResult<ProcessContainerResponse>> ProcessContainer(
        [FromForm] ProcessContainerRequest request)
    {
        try
        {
            // Read the XML content from the uploaded file
            string xmlContent;
            await using (var stream = request.XmlFile.OpenReadStream())
            using (var reader = new StreamReader(stream))
            {
                xmlContent = await reader.ReadToEndAsync();
            }

            var command = new ProcessContainerCommand
            {
                XmlContent = xmlContent,
                ProcessingRuleName = request.ProcessingRuleName
            };

            var result = await mediator.Send(command);
            return Ok(result);
        }
        catch (Exception ex)
        {
            logger.LogError("An error occurred while processing the container: {Message}", ex.Message);
            return StatusCode(500,
                new
                {
                    error = "An error occurred while processing the container"
                });
        }
    }

    /// <summary>
    /// Get all available processing rules
    /// </summary>
    /// <returns>List of processing rules</returns>
    [HttpGet("processing-rules")]
    [ProducesResponseType(typeof(List<ProcessingRuleDto>), 200)]
    public async Task<ActionResult<List<ProcessingRuleDto>>> GetProcessingRules()
    {
        var query = new GetProcessingRulesQuery();
        var result = await mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Get a specific processing rule by name
    /// </summary>
    /// <param name="ruleName">Name of the processing rule</param>
    /// <returns>The processing rule</returns>
    [HttpGet("processing-rules/{ruleName}")]
    [ProducesResponseType(typeof(ProcessingRuleDto), 200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<ProcessingRuleDto>> GetProcessingRule(string ruleName)
    {
        var query = new GetProcessingRuleQuery(ruleName);
        var result = await mediator.Send(query);

        return Ok(result);
    }

    /// <summary>
    /// Get paginated parcel processing results with search and filter capabilities
    /// </summary>
    /// <param name="request">The pagination and filter request</param>
    /// <returns>Paginated list of parcel processing results</returns>
    [HttpGet("results")]
    [ProducesResponseType(typeof(Response<PaginatedResult<ParcelProcessingResultDto>>), 200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> GetParcelProcessingResults([FromQuery] GetParcelProcessingResultsRequest request, CancellationToken cancellationToken)
    {
        var query = new GetParcelProcessingResultsQuery(request);
        var result = await mediator.Send(query, cancellationToken);
        return Ok(result);
    }
}


