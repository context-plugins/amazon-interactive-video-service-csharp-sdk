using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the ListStageSessions operation.
/// </summary>
public sealed record ListStageSessionsOperationRequest
{
    public ListStageSessionsRequest? Body { get; init; }
}
