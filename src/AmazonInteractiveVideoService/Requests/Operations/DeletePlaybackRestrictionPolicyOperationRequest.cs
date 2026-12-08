using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the DeletePlaybackRestrictionPolicy operation.
/// </summary>
public sealed record DeletePlaybackRestrictionPolicyOperationRequest
{
    public DeletePlaybackRestrictionPolicyRequest? Body { get; init; }
}
