using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the GetPlaybackRestrictionPolicy operation.
/// </summary>
public sealed record GetPlaybackRestrictionPolicyOperationRequest
{
    public GetPlaybackRestrictionPolicyRequest? Body { get; init; }
}
