using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the ListParticipants operation.
/// </summary>
public sealed record ListParticipantsOperationRequest
{
    public ListParticipantsRequest? Body { get; init; }
}
