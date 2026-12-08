using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Createrecordingconfiguration;

/// <summary>
/// The inputs of the CreateRecordingConfiguration operation.
/// </summary>
public sealed record CreateRecordingConfigurationOperationRequest
{
    public CreateRecordingConfigurationRequest? Body { get; init; }
}
