using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the ListCompositions operation.
/// </summary>
public sealed record ListCompositionsOperationRequest
{
    public ListCompositionsRequest? Body { get; init; }
}
