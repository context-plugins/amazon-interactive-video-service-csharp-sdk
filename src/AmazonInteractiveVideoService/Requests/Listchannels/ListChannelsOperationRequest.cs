using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Listchannels;

/// <summary>
/// The inputs of the ListChannels operation.
/// </summary>
public sealed record ListChannelsOperationRequest
{
    public ListChannelsRequest? Body { get; init; }
}
