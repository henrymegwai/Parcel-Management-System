using MediatR;
using Parca.Application.Dtos;
using Parca.Application.Models;

namespace Parca.Application.Features.ProcessingRule.Queries;

public record GetProcessingRulesQuery : IRequest<Response<List<ProcessingRuleDto>>>;

