using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the CreatePlaybackRestrictionPolicy operation.
/// </summary>
public sealed record CreatePlaybackRestrictionPolicyOperationRequest
{
    public CreatePlaybackRestrictionPolicyRequest? Body { get; init; }
}
