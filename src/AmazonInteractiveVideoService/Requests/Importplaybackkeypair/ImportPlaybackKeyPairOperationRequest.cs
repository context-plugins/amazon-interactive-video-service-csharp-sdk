using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Importplaybackkeypair;

/// <summary>
/// The inputs of the ImportPlaybackKeyPair operation.
/// </summary>
public sealed record ImportPlaybackKeyPairOperationRequest
{
    public ImportPlaybackKeyPairRequest? Body { get; init; }
}
