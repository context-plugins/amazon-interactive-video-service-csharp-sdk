using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the GetRoom operation.
/// </summary>
public sealed record GetRoomOperationRequest
{
    public GetRoomRequest? Body { get; init; }
}
