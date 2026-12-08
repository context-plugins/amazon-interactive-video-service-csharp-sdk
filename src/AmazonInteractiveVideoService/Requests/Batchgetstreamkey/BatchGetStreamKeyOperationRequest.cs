using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Batchgetstreamkey;

/// <summary>
/// The inputs of the BatchGetStreamKey operation.
/// </summary>
public sealed record BatchGetStreamKeyOperationRequest
{
    public BatchGetStreamKeyRequest? Body { get; init; }
}
