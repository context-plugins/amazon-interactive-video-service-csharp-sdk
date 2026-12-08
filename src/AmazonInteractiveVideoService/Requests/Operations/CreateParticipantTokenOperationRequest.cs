using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the CreateParticipantToken operation.
/// </summary>
public sealed record CreateParticipantTokenOperationRequest
{
    public CreateParticipantTokenRequest? Body { get; init; }
}
