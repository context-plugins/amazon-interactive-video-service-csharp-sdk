using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the DisconnectUser operation.
/// </summary>
public sealed record DisconnectUserOperationRequest
{
    public DisconnectUserRequest? Body { get; init; }
}
