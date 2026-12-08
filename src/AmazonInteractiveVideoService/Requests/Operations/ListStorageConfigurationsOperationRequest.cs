using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the ListStorageConfigurations operation.
/// </summary>
public sealed record ListStorageConfigurationsOperationRequest
{
    public ListStorageConfigurationsRequest? Body { get; init; }
}
