using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the ListPlaybackRestrictionPolicies operation.
/// </summary>
public sealed record ListPlaybackRestrictionPoliciesOperationRequest
{
    public ListPlaybackRestrictionPoliciesRequest? Body { get; init; }
}
