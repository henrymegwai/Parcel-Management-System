using MediatR;
using Microsoft.AspNetCore.Mvc;
using Parca.Application.Dtos;
using Parca.Application.Features.ParcelApproval.Commands;
using Parca.Application.Features.ParcelApproval.Queries;
using Parca.Application.Models;

namespace Parca.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ParcelApprovalController(IMediator mediator) : ControllerBase
{
    /// <summary>
    /// Get all parcels pending insurance approval
    /// </summary>
    [HttpGet("pending")]
    [ProducesResponseType(typeof(Response<List<PendingApprovalDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Response<List<PendingApprovalDto>>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetPendingApprovals(CancellationToken cancellationToken)
    {
        var query = new GetPendingApprovalsQuery();
        var result = await mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Approve or reject a high-value parcel
    /// </summary>
    [HttpPost("approve")]
    [ProducesResponseType(typeof(Response<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Response<bool>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ApproveParcel([FromBody] ApproveParcelRequest request, CancellationToken cancellationToken)
    {
        var command = new ApproveParcelCommand(request);
        var result = await mediator.Send(command, cancellationToken);
        if (!result.Status)
        {
            return BadRequest(result);
        }
        return Ok(result);
    }
}
