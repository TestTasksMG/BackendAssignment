namespace Assignment.ApiService;

public record GetResponse<T>(bool Success, T ResourceData, ErrorType? ErrorType);
