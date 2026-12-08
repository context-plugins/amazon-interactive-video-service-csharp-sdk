using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the CreateRoom operation.
/// </summary>
public sealed record CreateRoomOperationRequest
{
    public CreateRoomRequest? Body { get; init; }
}
