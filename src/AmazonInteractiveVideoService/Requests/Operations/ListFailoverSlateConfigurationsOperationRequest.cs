using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the ListFailoverSlateConfigurations operation.
/// </summary>
public sealed record ListFailoverSlateConfigurationsOperationRequest
{
    public ListFailoverSlateConfigurationsRequest? Body { get; init; }
}
