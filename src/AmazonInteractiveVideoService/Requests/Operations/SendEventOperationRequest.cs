using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the SendEvent operation.
/// </summary>
public sealed record SendEventOperationRequest
{
    public SendEventRequest? Body { get; init; }
}
