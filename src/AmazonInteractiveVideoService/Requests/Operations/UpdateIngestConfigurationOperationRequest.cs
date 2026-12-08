using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the UpdateIngestConfiguration operation.
/// </summary>
public sealed record UpdateIngestConfigurationOperationRequest
{
    public UpdateIngestConfigurationRequest? Body { get; init; }
}
