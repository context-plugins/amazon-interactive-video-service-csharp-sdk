using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Listplaybackkeypairs;

/// <summary>
/// The inputs of the ListPlaybackKeyPairs operation.
/// </summary>
public sealed record ListPlaybackKeyPairsOperationRequest
{
    public ListPlaybackKeyPairsRequest? Body { get; init; }
}
