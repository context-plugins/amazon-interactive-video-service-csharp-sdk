using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the CreateLoggingConfiguration operation.
/// </summary>
public sealed record CreateLoggingConfigurationOperationRequest
{
    public CreateLoggingConfigurationRequest? Body { get; init; }
}
