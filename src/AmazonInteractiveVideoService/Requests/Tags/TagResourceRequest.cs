using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Tags;

/// <summary>
/// The inputs of the TagResource operation.
/// </summary>
public sealed record TagResourceRequest
{
    /// <summary>
    /// ARN of the resource for which tags are to be added or updated. The ARN must be URL-encoded.
    /// </summary>
    public required string ResourceArn { get; init; }

    public TagsRequest? Body { get; init; }
}
