using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Stopstream;

/// <summary>
/// The inputs of the StopStream operation.
/// </summary>
public sealed record StopStreamOperationRequest
{
    public StopStreamRequest? Body { get; init; }
}
