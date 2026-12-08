using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the UpdateLoggingConfiguration operation.
/// </summary>
public sealed record UpdateLoggingConfigurationOperationRequest
{
    public UpdateLoggingConfigurationRequest? Body { get; init; }
}
