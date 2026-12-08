using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Getstreamkey;

/// <summary>
/// The inputs of the GetStreamKey operation.
/// </summary>
public sealed record GetStreamKeyOperationRequest
{
    public GetStreamKeyRequest? Body { get; init; }
}
