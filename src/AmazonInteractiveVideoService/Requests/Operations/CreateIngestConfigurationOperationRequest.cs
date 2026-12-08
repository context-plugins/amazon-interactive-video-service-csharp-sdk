using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the CreateIngestConfiguration operation.
/// </summary>
public sealed record CreateIngestConfigurationOperationRequest
{
    public CreateIngestConfigurationRequest? Body { get; init; }
}
