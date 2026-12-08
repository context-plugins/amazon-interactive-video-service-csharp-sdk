using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the GetStorageConfiguration operation.
/// </summary>
public sealed record GetStorageConfigurationOperationRequest
{
    public GetStorageConfigurationRequest? Body { get; init; }
}
