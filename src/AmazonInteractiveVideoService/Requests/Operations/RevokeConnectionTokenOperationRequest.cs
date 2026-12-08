using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the RevokeConnectionToken operation.
/// </summary>
public sealed record RevokeConnectionTokenOperationRequest
{
    public RevokeConnectionTokenRequest? Body { get; init; }
}
