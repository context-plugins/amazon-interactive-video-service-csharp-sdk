using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the StartComposition operation.
/// </summary>
public sealed record StartCompositionOperationRequest
{
    public StartCompositionRequest? Body { get; init; }
}
