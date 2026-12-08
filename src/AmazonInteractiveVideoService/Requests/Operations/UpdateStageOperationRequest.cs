using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the UpdateStage operation.
/// </summary>
public sealed record UpdateStageOperationRequest
{
    public UpdateStageRequest? Body { get; init; }
}
