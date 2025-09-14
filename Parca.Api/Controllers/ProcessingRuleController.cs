using MediatR;
using Microsoft.AspNetCore.Mvc;
using Parca.Application.Dtos;
using Parca.Application.Features.ProcessingRule.Commands;
using Parca.Application.Features.ProcessingRule.Queries;
using Parca.Api.Contracts;

namespace Parca.Api.Controllers;

[ApiController]
[Route("api/processingrule")]
public class ProcessingRuleController(IMediator mediator) : ControllerBase
{
    /// <summary>
    /// Get all processing rules
    /// </summary>
    /// <returns>List of all processing rules</returns>
    [HttpGet]
    [ProducesResponseType(typeof(List<ProcessingRuleDto>), 200)]
    public async Task<ActionResult<List<ProcessingRuleDto>>> GetAllProcessingRules(CancellationToken cancellationToken)
    {
        var query = new GetAllProcessingRulesQuery();
        var result = await mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Get a specific processing rule by ID
    /// </summary>
    /// <param name="id">Processing rule ID</param>
    /// <param name="cancellationToken"></param>
    /// <returns>The processing rule</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProcessingRuleDto), 200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<ProcessingRuleDto>> GetProcessingRuleById([FromRoute] int id, CancellationToken cancellationToken)
    {
        var query = new GetProcessingRuleByIdQuery { Id = id };
        var result = await mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Get a processing rule by name
    /// </summary>
    /// <param name="name">Processing rule name</param>
    /// <param name="cancellationToken"></param>
    /// <returns>The processing rule</returns>
    [HttpGet("byname/{name}")]
    [ProducesResponseType(typeof(ProcessingRuleDto), 200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<ProcessingRuleDto>> GetProcessingRuleByName([FromRoute] string name, CancellationToken cancellationToken)
    {
        var query = new GetProcessingRuleByNameQuery { Name = name };
        var result = await mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Get all active processing rules
    /// </summary>
    /// <returns>List of active processing rules</returns>
    [HttpGet("active")]
    [ProducesResponseType(typeof(List<ProcessingRuleDto>), 200)]
    public async Task<ActionResult<List<ProcessingRuleDto>>> GetActiveProcessingRules(CancellationToken cancellationToken)
    {
        var query = new GetActiveProcessingRulesQuery();
        var result = await mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Create a new processing rule
    /// </summary>
    /// <param name="request">Processing rule creation request</param>
    /// <param name="cancellationToken"></param>
    /// <returns>The created processing rule</returns>
    [HttpPost]
    [ProducesResponseType(typeof(ProcessingRuleDto), 201)]
    [ProducesResponseType(400)]
    public async Task<ActionResult<ProcessingRuleDto>> CreateProcessingRule(
        [FromBody] CreateProcessingRuleRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateProcessingRuleCommand
        {
            Name = request.Name,
            Description = request.Description,
            HighValueThreshold = request.HighValueThreshold,
            IsActive = request.IsActive
        };

        var result = await mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Update an existing processing rule
    /// </summary>
    /// <param name="id">Processing rule ID</param>
    /// <param name="request">Processing rule update request</param>
    /// <param name="cancellationToken"></param>
    /// <returns>The updated processing rule</returns>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ProcessingRuleDto), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<ProcessingRuleDto>> UpdateProcessingRule([FromRoute] int id,
        [FromBody] UpdateProcessingRuleRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateProcessingRuleCommand
        {
            Id = id,
            Name = request.Name,
            Description = request.Description,
            HighValueThreshold = request.HighValueThreshold,
            IsActive = request.IsActive
        };

        var result = await mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Delete a processing rule
    /// </summary>
    /// <param name="id">Processing rule ID</param>
    /// <param name="cancellationToken"></param>
    /// <returns>Success status</returns>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult> DeleteProcessingRule([FromRoute] int id, CancellationToken cancellationToken)
    {
        var command = new DeleteProcessingRuleCommand { Id = id };
        var result = await mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Activate a processing rule
    /// </summary>
    /// <param name="id">Processing rule ID</param>
    /// <param name="cancellationToken"></param>
    /// <returns>Success status</returns>
    [HttpPatch("{id:int}/activate")]
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult> ActivateProcessingRule([FromRoute] int id, CancellationToken cancellationToken)
    {
        var command = new ActivateProcessingRuleCommand { Id = id };
        var result = await mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Deactivate a processing rule
    /// </summary>
    /// <param name="id">Processing rule ID</param>
    /// <param name="cancellationToken"></param>
    /// <returns>Success status</returns>
    [HttpPatch("{id:int}/deactivate")]
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult> DeactivateProcessingRule([FromRoute] int id, CancellationToken cancellationToken)
    {
        var command = new DeactivateProcessingRuleCommand { Id = id };
        var result = await mediator.Send(command, cancellationToken);
        return Ok(result);
    }
}
