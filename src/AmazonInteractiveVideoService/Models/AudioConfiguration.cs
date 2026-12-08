using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Models;

namespace AmazonInteractiveVideoService.Models;

public record AudioConfiguration
{
    /// <summary>
    /// Codec used for the audio encoding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("codec")]
    public string? Codec { get; init; }

    /// <summary>
    /// The expected ingest bitrate (bits per second). This is configured in the encoder.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetBitrate")]
    public int? TargetBitrate { get; init; }

    /// <summary>
    /// Number of audio samples recorded per second.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sampleRate")]
    public int? SampleRate { get; init; }

    /// <summary>
    /// Number of audio channels.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("channels")]
    public int? Channels { get; init; }

    /// <summary>
    /// Name of the audio track (if the stream has an audio track). If multitrack is not enabled, this is Track0 (the sole track).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("track")]
    public string? Track { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
