using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Extensions;
using AmazonInteractiveVideoService.Core.Models;

namespace AmazonInteractiveVideoService.Models;

public record StreamSession
{
    /// <summary>
    /// Unique identifier for a live or previously live stream in the specified channel.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("streamId")]
    public string? StreamId { get; init; }

    /// <summary>
    /// Time when the channel went live. This is an ISO 8601 timestamp; note that this is returned as a string.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startTime")]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// Time when the channel went offline. This is an ISO 8601 timestamp; note that this is returned as a string. For live streams, this is NULL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endTime")]
    public DateTimeOffset? EndTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("channel")]
    public Channel? Channel { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ingestConfiguration")]
    public IngestConfiguration? IngestConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ingestConfigurations")]
    public IngestConfigurations? IngestConfigurations { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recordingConfiguration")]
    public RecordingConfiguration? RecordingConfiguration { get; init; }

    /// <summary>
    /// List of Amazon IVS events that the stream encountered. The list is sorted by most recent events and contains up to 500 events. For Amazon IVS events, see Using Amazon EventBridge with Amazon IVS.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("truncatedEvents")]
    public IReadOnlyList<StreamEvent>? TruncatedEvents { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failoverSlateConfiguration")]
    public FailoverSlateConfiguration? FailoverSlateConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StreamSession? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return StreamId.ValueEquals(other.StreamId)
            && StartTime.ValueEquals(other.StartTime)
            && EndTime.ValueEquals(other.EndTime)
            && Channel.ValueEquals(other.Channel)
            && IngestConfiguration.ValueEquals(other.IngestConfiguration)
            && IngestConfigurations.ValueEquals(other.IngestConfigurations)
            && RecordingConfiguration.ValueEquals(other.RecordingConfiguration)
            && TruncatedEvents.ValueEquals(other.TruncatedEvents)
            && FailoverSlateConfiguration.ValueEquals(other.FailoverSlateConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(StreamId);
        hash.AddValue(StartTime);
        hash.AddValue(EndTime);
        hash.AddValue(Channel);
        hash.AddValue(IngestConfiguration);
        hash.AddValue(IngestConfigurations);
        hash.AddValue(RecordingConfiguration);
        hash.AddValue(TruncatedEvents);
        hash.AddValue(FailoverSlateConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
