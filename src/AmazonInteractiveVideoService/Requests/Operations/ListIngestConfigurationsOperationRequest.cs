using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the ListIngestConfigurations operation.
/// </summary>
public sealed record ListIngestConfigurationsOperationRequest
{
    public ListIngestConfigurationsRequest? Body { get; init; }
}
