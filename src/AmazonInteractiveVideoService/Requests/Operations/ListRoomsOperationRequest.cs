using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the ListRooms operation.
/// </summary>
public sealed record ListRoomsOperationRequest
{
    public ListRoomsRequest? Body { get; init; }
}
