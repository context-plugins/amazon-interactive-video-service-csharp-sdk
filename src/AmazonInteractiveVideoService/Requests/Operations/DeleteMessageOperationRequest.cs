using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the DeleteMessage operation.
/// </summary>
public sealed record DeleteMessageOperationRequest
{
    public DeleteMessageRequest? Body { get; init; }
}
