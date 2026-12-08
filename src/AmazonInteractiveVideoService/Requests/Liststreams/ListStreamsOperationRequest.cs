using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Liststreams;

/// <summary>
/// The inputs of the ListStreams operation.
/// </summary>
public sealed record ListStreamsOperationRequest
{
    public ListStreamsRequest? Body { get; init; }
}
