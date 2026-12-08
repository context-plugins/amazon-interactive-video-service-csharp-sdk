using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the ListEncoderConfigurations operation.
/// </summary>
public sealed record ListEncoderConfigurationsOperationRequest
{
    public ListEncoderConfigurationsRequest? Body { get; init; }
}
