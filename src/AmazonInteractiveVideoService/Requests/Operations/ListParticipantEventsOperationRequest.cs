using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the ListParticipantEvents operation.
/// </summary>
public sealed record ListParticipantEventsOperationRequest
{
    public ListParticipantEventsRequest? Body { get; init; }
}
