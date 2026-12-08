using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the DeleteStorageConfiguration operation.
/// </summary>
public sealed record DeleteStorageConfigurationOperationRequest
{
    public DeleteStorageConfigurationRequest? Body { get; init; }
}
