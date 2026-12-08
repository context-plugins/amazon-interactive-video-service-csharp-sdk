using System;
using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Models;

namespace AmazonInteractiveVideoService.Models;

public record InsertAdBreakResponse
{
    /// <summary>
    /// Unique identifier for the ad break that was inserted into the playlist.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("adBreakId")]
    public string? AdBreakId { get; init; }

    /// <summary>
    /// Target start time for the inserted ad break.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetStartAt")]
    public DateTimeOffset? TargetStartAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
