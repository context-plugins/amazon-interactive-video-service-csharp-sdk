using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the DeletePublicKey operation.
/// </summary>
public sealed record DeletePublicKeyOperationRequest
{
    public DeletePublicKeyRequest? Body { get; init; }
}
