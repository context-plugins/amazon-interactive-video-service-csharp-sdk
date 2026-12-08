using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Liststreamkeys;

/// <summary>
/// The inputs of the ListStreamKeys operation.
/// </summary>
public sealed record ListStreamKeysOperationRequest
{
    public ListStreamKeysRequest? Body { get; init; }
}
