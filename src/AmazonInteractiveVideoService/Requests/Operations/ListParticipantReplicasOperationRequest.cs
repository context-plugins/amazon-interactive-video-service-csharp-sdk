using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the ListParticipantReplicas operation.
/// </summary>
public sealed record ListParticipantReplicasOperationRequest
{
    public ListParticipantReplicasRequest? Body { get; init; }
}
