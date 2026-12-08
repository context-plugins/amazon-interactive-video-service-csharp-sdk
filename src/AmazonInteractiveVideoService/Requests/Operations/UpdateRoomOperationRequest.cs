using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the UpdateRoom operation.
/// </summary>
public sealed record UpdateRoomOperationRequest
{
    public UpdateRoomRequest? Body { get; init; }
}
