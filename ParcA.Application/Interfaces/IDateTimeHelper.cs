using System;

namespace Parca.Application.Interfaces;

public interface IDateTimeHelper
{
    /// <summary>
    /// Gets the current date and time in UTC.
    /// </summary>
    /// <returns>The current date and time in UTC.</returns>
    DateTime GetCurrentUtcDateTime();
}
