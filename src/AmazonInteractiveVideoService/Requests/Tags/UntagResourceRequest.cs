using System.Collections.Generic;

namespace AmazonInteractiveVideoService.Requests.Tags;

/// <summary>
/// The inputs of the UntagResource operation.
/// </summary>
public sealed record UntagResourceRequest
{
    /// <summary>
    /// ARN of the resource for which tags are to be removed. The ARN must be URL-encoded.
    /// </summary>
    public required string ResourceArn { get; init; }

    /// <summary>
    /// Array of tag keys (strings) for the tags to be removed. See Best practices and strategies in Tagging Amazon Web Services Resources and Tag Editor for details, including restrictions that apply to tags and "Tag naming limits and requirements"; Amazon IVS has no service-specific constraints beyond what is documented there.
    /// </summary>
    public required IReadOnlyList<string> TagKeys { get; init; }
}
