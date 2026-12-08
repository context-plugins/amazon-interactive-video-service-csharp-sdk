using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the CreateAdConfiguration operation.
/// </summary>
public sealed record CreateAdConfigurationOperationRequest
{
    public CreateAdConfigurationRequest? Body { get; init; }
}
