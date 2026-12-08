using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Batchstartviewersessionrevocation;

/// <summary>
/// The inputs of the BatchStartViewerSessionRevocation operation.
/// </summary>
public sealed record BatchStartViewerSessionRevocationOperationRequest
{
    public BatchStartViewerSessionRevocationRequest? Body { get; init; }
}
