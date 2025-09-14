using MediatR;
using Parca.Application.Interfaces;
using Parca.Application.Models;

namespace Parca.Application.Features.Department.Commands;

public record DeactivateDepartmentCommand: ICommand<Response<string>>
{
    public int Id { get; init; }
}