using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the GetStage operation.
/// </summary>
public sealed record GetStageOperationRequest
{
    public GetStageRequest? Body { get; init; }
}
