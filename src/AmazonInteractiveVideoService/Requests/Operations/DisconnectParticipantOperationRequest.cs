using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the DisconnectParticipant operation.
/// </summary>
public sealed record DisconnectParticipantOperationRequest
{
    public DisconnectParticipantRequest? Body { get; init; }
}
