using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Models;

namespace AmazonInteractiveVideoService.Models;

public record CompositionRecordingHlsConfiguration
{
    /// <summary>
    /// Defines the target duration for recorded segments generated when using composite recording. Default: 2.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetSegmentDurationSeconds")]
    public int? TargetSegmentDurationSeconds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
