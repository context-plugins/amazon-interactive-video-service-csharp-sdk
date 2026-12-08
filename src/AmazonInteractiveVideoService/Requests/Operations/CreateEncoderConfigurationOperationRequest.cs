using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the CreateEncoderConfiguration operation.
/// </summary>
public sealed record CreateEncoderConfigurationOperationRequest
{
    public CreateEncoderConfigurationRequest? Body { get; init; }
}
