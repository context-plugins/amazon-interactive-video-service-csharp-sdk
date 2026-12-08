using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the ListPublicKeys operation.
/// </summary>
public sealed record ListPublicKeysOperationRequest
{
    public ListPublicKeysRequest? Body { get; init; }
}
