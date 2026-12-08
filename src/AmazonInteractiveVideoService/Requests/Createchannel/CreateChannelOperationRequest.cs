using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Createchannel;

/// <summary>
/// The inputs of the CreateChannel operation.
/// </summary>
public sealed record CreateChannelOperationRequest
{
    public CreateChannelRequest? Body { get; init; }
}
