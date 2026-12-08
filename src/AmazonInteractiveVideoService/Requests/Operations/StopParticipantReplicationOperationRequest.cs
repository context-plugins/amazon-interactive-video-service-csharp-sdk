using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the StopParticipantReplication operation.
/// </summary>
public sealed record StopParticipantReplicationOperationRequest
{
    public StopParticipantReplicationRequest? Body { get; init; }
}
