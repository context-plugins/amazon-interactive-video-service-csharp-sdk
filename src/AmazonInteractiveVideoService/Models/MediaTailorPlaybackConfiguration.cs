using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Models;

namespace AmazonInteractiveVideoService.Models;

public record MediaTailorPlaybackConfiguration
{
    /// <summary>
    /// ARN of the customer-created EMT PlaybackConfiguration resource in the same region and account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("playbackConfigurationArn")]
    public string? PlaybackConfigurationArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
