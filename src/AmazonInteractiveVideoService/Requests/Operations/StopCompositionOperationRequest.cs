using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the StopComposition operation.
/// </summary>
public sealed record StopCompositionOperationRequest
{
    public StopCompositionRequest? Body { get; init; }
}
