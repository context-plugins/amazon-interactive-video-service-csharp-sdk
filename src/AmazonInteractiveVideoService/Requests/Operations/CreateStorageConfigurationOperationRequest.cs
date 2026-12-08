using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the CreateStorageConfiguration operation.
/// </summary>
public sealed record CreateStorageConfigurationOperationRequest
{
    public CreateStorageConfigurationRequest? Body { get; init; }
}
