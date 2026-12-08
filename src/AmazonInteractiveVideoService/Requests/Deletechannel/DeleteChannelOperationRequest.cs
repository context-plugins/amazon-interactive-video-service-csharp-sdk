using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Deletechannel;

/// <summary>
/// The inputs of the DeleteChannel operation.
/// </summary>
public sealed record DeleteChannelOperationRequest
{
    public DeleteChannelRequest? Body { get; init; }
}
