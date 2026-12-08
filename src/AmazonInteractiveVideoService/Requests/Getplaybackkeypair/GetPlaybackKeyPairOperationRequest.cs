using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Getplaybackkeypair;

/// <summary>
/// The inputs of the GetPlaybackKeyPair operation.
/// </summary>
public sealed record GetPlaybackKeyPairOperationRequest
{
    public GetPlaybackKeyPairRequest? Body { get; init; }
}
