using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the ImportPublicKey operation.
/// </summary>
public sealed record ImportPublicKeyOperationRequest
{
    public ImportPublicKeyRequest? Body { get; init; }
}
