using Parca.Application.Dtos;
using Parca.Application.Interfaces;
using Parca.Application.Models;

namespace Parca.Application.Features.ParcelApproval.Queries;

public record GetPendingApprovalsQuery() : IQuery<Response<List<PendingApprovalDto>>>;
