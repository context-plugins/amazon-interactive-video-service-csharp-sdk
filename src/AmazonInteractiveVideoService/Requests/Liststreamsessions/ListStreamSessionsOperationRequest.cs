using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Liststreamsessions;

/// <summary>
/// The inputs of the ListStreamSessions operation.
/// </summary>
public sealed record ListStreamSessionsOperationRequest
{
    public ListStreamSessionsRequest? Body { get; init; }
}
