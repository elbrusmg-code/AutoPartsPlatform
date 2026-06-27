using AutoParts.Business.Common.Interfaces;

namespace AutoParts.Business.Common.Models;

public class DateTimeService : IDateTimeService
{
    public DateTime UtcNow => DateTime.UtcNow;
}
