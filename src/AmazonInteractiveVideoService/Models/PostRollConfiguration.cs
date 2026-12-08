using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Models;

namespace AmazonInteractiveVideoService.Models;

public record PostRollConfiguration
{
    /// <summary>
    /// Duration of the post-roll ad break, in seconds.
    /// </summary>
    [JsonPropertyName("durationSeconds")]
    public required int DurationSeconds { get; init; }

    /// <summary>
    /// Whether the post-roll ad configuration is enabled.
    /// </summary>
    [JsonPropertyName("enabled")]
    public required bool Enabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
