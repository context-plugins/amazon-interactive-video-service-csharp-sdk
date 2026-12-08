using System;
using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Models;

namespace AmazonInteractiveVideoService.Models;

public record BatchStartViewerSessionRevocationViewerSession
{
    /// <summary>
    /// The ARN of the channel associated with the viewer session to revoke.
    /// </summary>
    [JsonPropertyName("channelArn")]
    public required string ChannelArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the viewer associated with the viewer session to revoke. Do not use this field for personally identifying, confidential, or sensitive information.
    /// </summary>
    [JsonPropertyName("viewerId")]
    public required string ViewerId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An optional filter on which versions of the viewer session to revoke. All versions less than or equal to the specified version will be revoked. Default: 0.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("viewerSessionVersionsLessThanOrEqualTo")]
    public int? ViewerSessionVersionsLessThanOrEqualTo { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
