using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the DeleteIngestConfiguration operation.
/// </summary>
public sealed record DeleteIngestConfigurationOperationRequest
{
    public DeleteIngestConfigurationRequest? Body { get; init; }
}
