using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the ListLoggingConfigurations operation.
/// </summary>
public sealed record ListLoggingConfigurationsOperationRequest
{
    public ListLoggingConfigurationsRequest? Body { get; init; }
}
