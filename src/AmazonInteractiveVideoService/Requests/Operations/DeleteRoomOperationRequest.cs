using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the DeleteRoom operation.
/// </summary>
public sealed record DeleteRoomOperationRequest
{
    public DeleteRoomRequest? Body { get; init; }
}
