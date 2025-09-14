using FluentResults;

namespace Parca.Application.Models;

public record Response<T>(bool Status, T Data, string Message, Result Error = null!);