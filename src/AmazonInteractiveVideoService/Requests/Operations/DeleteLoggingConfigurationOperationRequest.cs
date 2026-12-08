using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the DeleteLoggingConfiguration operation.
/// </summary>
public sealed record DeleteLoggingConfigurationOperationRequest
{
    public DeleteLoggingConfigurationRequest? Body { get; init; }
}
