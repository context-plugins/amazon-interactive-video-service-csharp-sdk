using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Putmetadata;

/// <summary>
/// The inputs of the PutMetadata operation.
/// </summary>
public sealed record PutMetadataOperationRequest
{
    public PutMetadataRequest? Body { get; init; }
}
