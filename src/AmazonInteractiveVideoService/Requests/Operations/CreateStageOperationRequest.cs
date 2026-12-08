using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the CreateStage operation.
/// </summary>
public sealed record CreateStageOperationRequest
{
    public CreateStageRequest? Body { get; init; }
}
