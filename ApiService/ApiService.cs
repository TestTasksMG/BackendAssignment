using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Assignment.ApiService;

/// <summary>
/// "use Read/Write pattern for parallel access on IApiService methods where updating resource will block reading
/// on same ResourceId, but reading should not block updating or parallel reading on same ResourceId"
/// (quoted from Instructions.txt file) understood it as follows: 
/// updating request should wait for currently running reads to finish before updating starts, otherwise reads may return mangled (partially updated) data
/// TODO: monitor memory usage and skip caching on retrieval when memory limit is reached, or otherwise prevent running out of memory, e.g. by rethinking non-expiration requirement
/// TODO: consider periodical or conditional pruning of both _clients and _resources
/// </summary>
/// <typeparam name="TResource"></typeparam>
internal sealed class ApiService<TResource> : IApiService<TResource>
{
    private readonly IResourceProvider<TResource> _resourceProvider;
    private readonly ITimeProvider _timeProvider;
    private readonly ThrottleSettings _settings;

    private readonly object _throttleLock = new();
    /// <summary>
    /// assuming that IP addresses (used as keys in this dictionary) are always provided in correct format (in production should either check their format or somehow ensure that this code is used only where assumtion of their correctness can be guaranteed by calling code)
    /// TODO: consider possible size of _clients dictionary if flooded with IPv6 addresses, if it may become excessive then consider storing ip addresses as integer numbers instead of strings to save memory and/or throttling entire subnets (as drastic measure)
    /// </summary>
    private readonly Dictionary<string, ClientThrottleState> _clients =
        new(StringComparer.Ordinal);

    private readonly object _resourcesLock = new();
    private readonly Dictionary<string, ResourceState> _resources =
        new(StringComparer.Ordinal);

    public ApiService(
        ThrottleSettings settings,
        IResourceProvider<TResource> resourceProvider,
        ITimeProvider timeProvider)
    {
        ArgumentNullException.ThrowIfNull(settings);
        ArgumentNullException.ThrowIfNull(resourceProvider);
        ArgumentNullException.ThrowIfNull(timeProvider);

        if (settings.ThrottleInterval <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(settings), "ThrottleInterval must be positive.");

        if (settings.MaxRequestsPerIp <= 0)
            throw new ArgumentOutOfRangeException(nameof(settings), "MaxRequestsPerIp must be positive.");

        if (settings.BanTimeOut < TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(settings), "BanTimeOut cannot be negative.");

        _settings = settings;
        _resourceProvider = resourceProvider;
        _timeProvider = timeProvider;
    }

    /// <summary>
    /// TODO: consider re-retrieving the resource when it is cached with HasValue = false
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    public Task<GetResponse<TResource>> GetResource(GetRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (!IsRequestAllowed(request.IpAddress))
            return Task.FromResult(new GetResponse<TResource>(false, default!, ErrorType.Throttled));

        var state = GetResourceState(request.ResourceId);
        state.Lock.EnterReadLock();

        try
        {
            if (state.HasValue)
                return Task.FromResult(new GetResponse<TResource>(true, state.Value!, null));
        }
        finally
        {
            state.Lock.ExitReadLock();
        }

        state.Lock.EnterWriteLock();
        try
        {
            if (!state.HasValue)
            {
                state.Value = _resourceProvider.GetResource(request.ResourceId);
                state.HasValue = true;
            }

            return Task.FromResult(new GetResponse<TResource>(true, state.Value!, null));
        }
        catch
        {
            return Task.FromResult(new GetResponse<TResource>(false, default!, ErrorType.FailedToRetrieve));
            throw; // TODO process the exception here instead of re-throwing it
        }
        finally
        {
            state.Lock.ExitWriteLock();
        }
    }

    public Task<AddOrUpdateResponse> AddOrUpdateResource(AddOrUpdateRequest<TResource> request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (!IsRequestAllowed(request.IpAddress))
            return Task.FromResult(new AddOrUpdateResponse(false, ErrorType.Throttled));

        var state = GetResourceState(request.ResourceId);
        state.Lock.EnterWriteLock();

        try
        {
            _resourceProvider.AddOrUpdateResource(request.ResourceId, request.Resource);
            state.Value = request.Resource;
            state.HasValue = true;

            return Task.FromResult(new AddOrUpdateResponse(true, null));
        }
        finally
        {
            state.Lock.ExitWriteLock();
        }
    }

    private ResourceState GetResourceState(string resourceId)
    {
        lock (_resourcesLock)
        {
            if (!_resources.TryGetValue(resourceId, out var state))
            {
                state = new ResourceState();
                _resources.Add(resourceId, state);
            }

            return state;
        }
    }

    private bool IsRequestAllowed(string ipAddress)
    {
        lock (_throttleLock)
        {
            var now = _timeProvider.UtcNow;

            if (!_clients.TryGetValue(ipAddress, out var state))
            {
                state = new ClientThrottleState();
                _clients.Add(ipAddress, state);
            }

            if (now < state.BannedUntilUtc)
                return false;

            var interval = GetIntervalIndex(now);
            if (interval != state.IntervalIndex)
            {
                state.IntervalIndex = interval;
                state.RequestCount = 0;
            }

            state.RequestCount++;

            if (state.RequestCount <= _settings.MaxRequestsPerIp)
                return true;

            state.BannedUntilUtc = now + _settings.BanTimeOut;
            return false;
        }
    }

    private long GetIntervalIndex(DateTime now)
    {
        if (now <= _settings.IntervalRootUtc)
            return 0;

        return (now - _settings.IntervalRootUtc).Ticks / _settings.ThrottleInterval.Ticks;
    }

    private sealed class ResourceState
    {
        public ReaderWriterLockSlim Lock { get; } = new(LockRecursionPolicy.NoRecursion);
        /// <summary>
        /// if null then resource provider returned null, as opposed to this resource was not cached
        /// </summary>
        public TResource? Value { get; set; }
        public bool HasValue { get; set; }
    }

    private sealed class ClientThrottleState
    {
        public long IntervalIndex { get; set; }
        public int RequestCount { get; set; }
        public DateTime BannedUntilUtc { get; set; } = DateTime.MinValue;
    }
}
