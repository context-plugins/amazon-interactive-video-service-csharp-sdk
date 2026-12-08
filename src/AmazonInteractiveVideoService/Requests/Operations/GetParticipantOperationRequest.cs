using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the GetParticipant operation.
/// </summary>
public sealed record GetParticipantOperationRequest
{
    public GetParticipantRequest? Body { get; init; }
}
