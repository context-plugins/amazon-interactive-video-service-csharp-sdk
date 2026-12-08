namespace AmazonInteractiveVideoService.Requests.Tags;

/// <summary>
/// The inputs of the ListTagsForResource operation.
/// </summary>
public sealed record ListTagsForResourceRequest
{
    /// <summary>
    /// The ARN of the resource to be retrieved. The ARN must be URL-encoded.
    /// </summary>
    public required string ResourceArn { get; init; }
}
