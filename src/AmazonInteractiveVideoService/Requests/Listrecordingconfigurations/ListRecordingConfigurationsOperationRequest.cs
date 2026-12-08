using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Listrecordingconfigurations;

/// <summary>
/// The inputs of the ListRecordingConfigurations operation.
/// </summary>
public sealed record ListRecordingConfigurationsOperationRequest
{
    public ListRecordingConfigurationsRequest? Body { get; init; }
}
