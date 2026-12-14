namespace Assignment.ApiService;

public record AddOrUpdateRequest<T>(string IpAddress, string ResourceId, T Resource);
