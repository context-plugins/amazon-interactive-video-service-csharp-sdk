using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Createstreamkey;

/// <summary>
/// The inputs of the CreateStreamKey operation.
/// </summary>
public sealed record CreateStreamKeyOperationRequest
{
    public CreateStreamKeyRequest? Body { get; init; }
}
