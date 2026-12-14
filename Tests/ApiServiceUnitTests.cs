using Assignment.ApiService;
using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Assignment.Tests
{
    /// <summary>
    /// TODO: write and check unit tests for following cases:
    /// invalid ThrottleSettings passed to ApiService constructor
    /// different resource IDs don’t block each other 
    /// update refreshes the cache
    /// update excludes reads for the same ID
    /// update waits for reads that are in progress when it is called
    /// concurrent reads
    /// concurrent cache miss (should call IResourceProvider.AddOrUpdateResource() only once per resource)
    /// throttling covers AddOrUpdateResource() method (throttling for GetResource() method is already tested in IncludedBasicUnitTests.cs)
    /// throttling is isolated by IP
    /// throttling interval boundary behavior
    /// throttling ban expiration
    /// resource provider exceptions
    /// null resources returned by resource provider
    /// </summary>
    public class ApiServiceUnitTests
    {
    }
}
