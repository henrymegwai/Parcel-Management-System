using MediatR;
using Microsoft.AspNetCore.Mvc;
using Parca.Application.Dtos;
using Parca.Application.Features.Department.Commands;
using Parca.Application.Features.Department.Queries;

namespace Parca.Api.Controllers;

[ApiController]
[Route("api/department")]
public class DepartmentController(IMediator mediator) : ControllerBase
{
    /// <summary>
    /// Get all departments with summary information
    /// </summary>
    /// <returns>Summary of all departments</returns>
    [HttpGet]
    [ProducesResponseType(typeof(DepartmentSummaryDto), 200)]
    public async Task<ActionResult<DepartmentSummaryDto>> GetAllDepartments(CancellationToken cancellationToken)
    {
        var query = new GetAllDepartmentsQuery();
        var result = await mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Get a specific department by ID
    /// </summary>
    /// <param name="id">Department ID</param>
    /// <param name="cancellationToken"></param>
    /// <returns>The department</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(DepartmentDto), 200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<DepartmentDto>> GetDepartmentById([FromRoute]int id, CancellationToken cancellationToken)
    {
        var query = new GetDepartmentByIdQuery { Id = id };
        var result = await mediator.Send(query, cancellationToken);
        
        return Ok(result);
    }

    /// <summary>
    /// Get a department by name
    /// </summary>
    /// <param name="name">Department name</param>
    /// <param name="cancellationToken"></param>
    /// <returns>The department</returns>
    [HttpGet("{name}")]
    [ProducesResponseType(typeof(DepartmentDto), 200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<DepartmentDto>> GetDepartmentByName([FromQuery]string name, 
        CancellationToken cancellationToken)
    {
        var query = new GetDepartmentByNameQuery { Name = name };
        var result = await mediator.Send(query, cancellationToken);
        
        return Ok(result);
    }

    /// <summary>
    /// Get all active departments
    /// </summary>
    /// <returns>List of active departments</returns>
    [HttpGet("active")]
    [ProducesResponseType(typeof(List<DepartmentDto>), 200)]
    public async Task<ActionResult<List<DepartmentDto>>> GetActiveDepartments(CancellationToken cancellationToken)
    {
        var query = new GetActiveDepartmentsQuery();
        var result = await mediator.Send(query,cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Get departments by processing rule
    /// </summary>
    /// <param name="processingRuleId">Processing rule ID</param>
    /// <param name="cancellationToken"></param>
    /// <returns>List of departments for the processing rule</returns>
    [HttpGet("processingrule/{processingRuleId:int}")]
    [ProducesResponseType(typeof(List<DepartmentDto>), 200)]
    public async Task<ActionResult<List<DepartmentDto>>> GetDepartmentsByProcessingRule([FromQuery]int processingRuleId,
        CancellationToken cancellationToken)
    {
        var query = new GetDepartmentsByProcessingRuleQuery { ProcessingRuleId = processingRuleId };
        var result = await mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Create a new department
    /// </summary>
    /// <param name="request">Department creation request</param>
    /// <param name="cancellationToken"></param>
    /// <returns>The created department</returns>
    [HttpPost]
    [ProducesResponseType(typeof(DepartmentDto), 201)]
    [ProducesResponseType(400)]
    public async Task<ActionResult<DepartmentDto>> CreateDepartment([FromBody] CreateDepartmentRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateDepartmentCommand
        {
            Name = request.Name,
            MinWeight = request.MinWeight,
            MaxWeight = request.MaxWeight,
            ProcessingRuleId = request.ProcessingRuleId.GetValueOrDefault()
        };

        var result = await mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Update an existing department
    /// </summary>
    /// <param name="id">Department ID</param>
    /// <param name="request">Department update request</param>
    /// <param name="cancellationToken"></param>
    /// <returns>The updated department</returns>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(DepartmentDto), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<DepartmentDto>> UpdateDepartment(
        [FromQuery]int id, 
        [FromBody] UpdateDepartmentRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new UpdateDepartmentCommand
        {
            Id = id,
            Name = request.Name,
            MinWeight = request.MinWeight,
            MaxWeight = request.MaxWeight,
            ProcessingRuleId = request.ProcessingRuleId ?? 0,
            IsActive = request.IsActive
        }, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Delete a department
    /// </summary>
    /// <param name="id">Department ID</param>
    /// <returns>Success status</returns>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult> DeleteDepartment(int id)
    {
        var command = new DeleteDepartmentCommand { Id = id };
        var result = await mediator.Send(command);
        
        return Ok(result);
    }

    /// <summary>
    /// Activate a department
    /// </summary>
    /// <param name="id">Department ID</param>
    /// <returns>Success status</returns>
    [HttpPatch("{id:int}/activate")]
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult> ActivateDepartment(int id)
    {
        var command = new ActivateDepartmentCommand { Id = id };
        var result = await mediator.Send(command);
     
        return Ok(result);
    }

    /// <summary>
    /// Deactivate a department
    /// </summary>
    /// <param name="id">Department ID</param>
    /// <returns>Success status</returns>
    [HttpPatch("{id:int}/deactivate")]
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult> DeactivateDepartment(int id)
    {
        var command = new DeactivateDepartmentCommand { Id = id };
        var result = await mediator.Send(command);
        return Ok(result);
    }
}

