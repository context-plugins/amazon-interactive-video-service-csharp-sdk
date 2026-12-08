using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Deleterecordingconfiguration;

/// <summary>
/// The inputs of the DeleteRecordingConfiguration operation.
/// </summary>
public sealed record DeleteRecordingConfigurationOperationRequest
{
    public DeleteRecordingConfigurationRequest? Body { get; init; }
}
