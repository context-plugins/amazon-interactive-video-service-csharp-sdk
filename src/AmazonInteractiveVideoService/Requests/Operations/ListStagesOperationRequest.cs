using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the ListStages operation.
/// </summary>
public sealed record ListStagesOperationRequest
{
    public ListStagesRequest? Body { get; init; }
}
