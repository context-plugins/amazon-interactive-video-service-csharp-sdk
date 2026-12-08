using System;
using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Models;

namespace AmazonInteractiveVideoService.Models;

public record InsertAdBreakRequest
{
    /// <summary>
    /// ARN of the channel into which the ad break is inserted.
    /// </summary>
    [JsonPropertyName("channelArn")]
    public required string ChannelArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Duration of the ad break, in seconds.
    /// </summary>
    [JsonPropertyName("durationSeconds")]
    public required int DurationSeconds { get; init; }

    /// <summary>
    /// Caller-specified unique identifier for the ad break to insert into the playlist.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("adBreakId")]
    public string? AdBreakId { get; init; }

    /// <summary>
    /// Target time at which the ad break starts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetStartAt")]
    public DateTimeOffset? TargetStartAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
