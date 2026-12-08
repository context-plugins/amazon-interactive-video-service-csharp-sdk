using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Getrecordingconfiguration;

/// <summary>
/// The inputs of the GetRecordingConfiguration operation.
/// </summary>
public sealed record GetRecordingConfigurationOperationRequest
{
    public GetRecordingConfigurationRequest? Body { get; init; }
}
