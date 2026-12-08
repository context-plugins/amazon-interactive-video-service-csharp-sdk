using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the GetPublicKey operation.
/// </summary>
public sealed record GetPublicKeyOperationRequest
{
    public GetPublicKeyRequest? Body { get; init; }
}
