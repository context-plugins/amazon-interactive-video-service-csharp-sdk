using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the GetStageSession operation.
/// </summary>
public sealed record GetStageSessionOperationRequest
{
    public GetStageSessionRequest? Body { get; init; }
}
