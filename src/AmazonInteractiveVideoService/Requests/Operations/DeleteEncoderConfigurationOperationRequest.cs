using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the DeleteEncoderConfiguration operation.
/// </summary>
public sealed record DeleteEncoderConfigurationOperationRequest
{
    public DeleteEncoderConfigurationRequest? Body { get; init; }
}
