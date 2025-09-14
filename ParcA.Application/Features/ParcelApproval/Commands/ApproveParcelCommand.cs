using Parca.Application.Dtos;
using Parca.Application.Interfaces;
using Parca.Application.Models;

namespace Parca.Application.Features.ParcelApproval.Commands;

public record ApproveParcelCommand(ApproveParcelRequest Request) : ICommand<Response<bool>>;
