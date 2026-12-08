using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Deleteplaybackkeypair;

/// <summary>
/// The inputs of the DeletePlaybackKeyPair operation.
/// </summary>
public sealed record DeletePlaybackKeyPairOperationRequest
{
    public DeletePlaybackKeyPairRequest? Body { get; init; }
}
