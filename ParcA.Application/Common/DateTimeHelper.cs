using System;
using Parca.Application.Interfaces;

namespace Parca.Application.Common;

public class DateTimeHelper : IDateTimeHelper
{
    public DateTime GetCurrentUtcDateTime() => DateTime.UtcNow;
}