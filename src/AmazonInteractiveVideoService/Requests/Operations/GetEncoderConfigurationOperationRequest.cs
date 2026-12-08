using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the GetEncoderConfiguration operation.
/// </summary>
public sealed record GetEncoderConfigurationOperationRequest
{
    public GetEncoderConfigurationRequest? Body { get; init; }
}
