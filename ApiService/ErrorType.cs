namespace Assignment.ApiService;

/// <summary>
/// TODO: consider adding ErrorType for when resource retrieval from resource provider (rather than cache) fails, or multiple ErrorType's for different reasons for failure (add capability to return reason to IResourceProvider.AddOrUpdateResource() method) e.g. different ErrorType for each possible http return code if resources are de-facto retrieved via http
/// </summary>
public enum ErrorType
{
    Throttled,
    FailedToRetrieve
}
