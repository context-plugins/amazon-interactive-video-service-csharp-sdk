using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the GetIngestConfiguration operation.
/// </summary>
public sealed record GetIngestConfigurationOperationRequest
{
    public GetIngestConfigurationRequest? Body { get; init; }
}
