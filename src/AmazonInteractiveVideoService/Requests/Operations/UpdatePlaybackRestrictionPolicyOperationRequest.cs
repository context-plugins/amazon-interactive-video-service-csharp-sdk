using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the UpdatePlaybackRestrictionPolicy operation.
/// </summary>
public sealed record UpdatePlaybackRestrictionPolicyOperationRequest
{
    public UpdatePlaybackRestrictionPolicyRequest? Body { get; init; }
}
