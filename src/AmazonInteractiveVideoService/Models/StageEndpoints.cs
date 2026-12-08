using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Models;

namespace AmazonInteractiveVideoService.Models;

public record StageEndpoints
{
    /// <summary>
    /// Events endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("events")]
    public string? Events { get; init; }

    /// <summary>
    /// The endpoint to be used for IVS real-time streaming using the WHIP protocol.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("whip")]
    public string? Whip { get; init; }

    /// <summary>
    /// The endpoint to be used for IVS real-time streaming using the RTMP protocol.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rtmp")]
    public string? Rtmp { get; init; }

    /// <summary>
    /// The endpoint to be used for IVS real-time streaming using the RTMPS protocol.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rtmps")]
    public string? Rtmps { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
