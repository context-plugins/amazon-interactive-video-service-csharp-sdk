using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the StartParticipantReplication operation.
/// </summary>
public sealed record StartParticipantReplicationOperationRequest
{
    public StartParticipantReplicationRequest? Body { get; init; }
}
