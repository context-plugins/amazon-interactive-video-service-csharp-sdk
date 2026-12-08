using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the GetAdConfiguration operation.
/// </summary>
public sealed record GetAdConfigurationOperationRequest
{
    public GetAdConfigurationRequest? Body { get; init; }
}
