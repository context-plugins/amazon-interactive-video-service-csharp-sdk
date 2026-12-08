using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Deletestreamkey;

/// <summary>
/// The inputs of the DeleteStreamKey operation.
/// </summary>
public sealed record DeleteStreamKeyOperationRequest
{
    public DeleteStreamKeyRequest? Body { get; init; }
}
