using System;

namespace Assignment.ApiService;

/// <summary>
/// should be registered as "local" singleton (e.g. with builder.Services.AddSingleton() call if used with ASP.NET MVC framework),
/// ApiServiceFactory class itself should NOT be turned into literal/global singleton
/// </summary>
public static class ApiServiceFactory
{
    public static IApiService<T> CreateApiService<T>(ThrottleSettings throttleSettings,
                                                     IResourceProvider<T> resourceProvider,
                                                     ITimeProvider timeProvider)
    {
        // add your constructor/creation logic here
        return new ApiService<T>(throttleSettings, resourceProvider, timeProvider);
    }
}
