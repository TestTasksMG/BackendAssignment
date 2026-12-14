using System;

namespace Assignment.ApiService;

public interface ITimeProvider
{
    public DateTime UtcNow { get; }
}