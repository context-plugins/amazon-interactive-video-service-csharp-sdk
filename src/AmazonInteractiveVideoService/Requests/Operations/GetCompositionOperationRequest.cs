using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the GetComposition operation.
/// </summary>
public sealed record GetCompositionOperationRequest
{
    public GetCompositionRequest? Body { get; init; }
}
