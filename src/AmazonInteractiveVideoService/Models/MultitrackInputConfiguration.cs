using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Models;
using AmazonInteractiveVideoService.Models.Enums;

namespace AmazonInteractiveVideoService.Models;

public record MultitrackInputConfiguration
{
    /// <summary>
    /// Indicates whether multitrack input is enabled. Can be set to true only if channel type is STANDARD. Setting enabled to true with any other channel type will cause an exception. If true, then policy, maximumResolution, and containerFormat are required, and containerFormat must be set to FRAGMENTED_MP4. Default: false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enabled")]
    public bool? Enabled { get; init; }

    /// <summary>
    /// Indicates whether multitrack input is allowed or required. Required if enabled is true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("policy")]
    public Policy? Policy { get; init; }

    /// <summary>
    /// Maximum resolution for multitrack input. Required if enabled is true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maximumResolution")]
    public MaximumResolution? MaximumResolution { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
