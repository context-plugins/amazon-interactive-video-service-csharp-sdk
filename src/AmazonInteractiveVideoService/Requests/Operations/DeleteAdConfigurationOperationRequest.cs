using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the DeleteAdConfiguration operation.
/// </summary>
public sealed record DeleteAdConfigurationOperationRequest
{
    public DeleteAdConfigurationRequest? Body { get; init; }
}
