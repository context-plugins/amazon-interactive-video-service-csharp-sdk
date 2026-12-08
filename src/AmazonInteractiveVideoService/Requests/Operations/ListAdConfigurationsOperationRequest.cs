using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the ListAdConfigurations operation.
/// </summary>
public sealed record ListAdConfigurationsOperationRequest
{
    public ListAdConfigurationsRequest? Body { get; init; }
}
