using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Startviewersessionrevocation;

/// <summary>
/// The inputs of the StartViewerSessionRevocation operation.
/// </summary>
public sealed record StartViewerSessionRevocationOperationRequest
{
    public StartViewerSessionRevocationRequest? Body { get; init; }
}
