using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Updatechannel;

/// <summary>
/// The inputs of the UpdateChannel operation.
/// </summary>
public sealed record UpdateChannelOperationRequest
{
    public UpdateChannelRequest? Body { get; init; }
}
