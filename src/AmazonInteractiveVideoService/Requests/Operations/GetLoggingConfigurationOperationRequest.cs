using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the GetLoggingConfiguration operation.
/// </summary>
public sealed record GetLoggingConfigurationOperationRequest
{
    public GetLoggingConfigurationRequest? Body { get; init; }
}
