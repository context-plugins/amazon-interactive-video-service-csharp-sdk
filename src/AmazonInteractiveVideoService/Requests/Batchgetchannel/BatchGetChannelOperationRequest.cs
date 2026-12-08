using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Batchgetchannel;

/// <summary>
/// The inputs of the BatchGetChannel operation.
/// </summary>
public sealed record BatchGetChannelOperationRequest
{
    public BatchGetChannelRequest? Body { get; init; }
}
