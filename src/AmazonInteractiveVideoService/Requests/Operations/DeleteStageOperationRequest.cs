using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the DeleteStage operation.
/// </summary>
public sealed record DeleteStageOperationRequest
{
    public DeleteStageRequest? Body { get; init; }
}
