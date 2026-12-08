using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Getchannel;

/// <summary>
/// The inputs of the GetChannel operation.
/// </summary>
public sealed record GetChannelOperationRequest
{
    public GetChannelRequest? Body { get; init; }
}
