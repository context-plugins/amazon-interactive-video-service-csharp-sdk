using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Getstream;

/// <summary>
/// The inputs of the GetStream operation.
/// </summary>
public sealed record GetStreamOperationRequest
{
    public GetStreamRequest? Body { get; init; }
}
