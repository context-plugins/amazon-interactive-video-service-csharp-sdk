using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the UpdateAdConfiguration operation.
/// </summary>
public sealed record UpdateAdConfigurationOperationRequest
{
    public UpdateAdConfigurationRequest? Body { get; init; }
}
