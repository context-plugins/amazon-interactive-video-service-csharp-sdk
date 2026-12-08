using System;
using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Models;

namespace AmazonInteractiveVideoService.Models;

public record Destination
{
    /// <summary>
    /// Unique identifier for this destination, assigned by IVS.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// State of the Composition Destination.
    /// </summary>
    [JsonPropertyName("state")]
    public required string State
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// UTC time of the destination start. This is an ISO 8601 timestamp; note that this is returned as a string.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startTime")]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// UTC time of the destination end. This is an ISO 8601 timestamp; note that this is returned as a string.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endTime")]
    public DateTimeOffset? EndTime { get; init; }

    [JsonPropertyName("configuration")]
    public required IvsrealtimeDestinationConfiguration Configuration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("detail")]
    public DestinationDetail? Detail { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
