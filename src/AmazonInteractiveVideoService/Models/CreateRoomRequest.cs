using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Extensions;
using AmazonInteractiveVideoService.Core.Models;

namespace AmazonInteractiveVideoService.Models;

public record CreateRoomRequest
{
    /// <summary>
    /// Room name. The value does not need to be unique.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// Maximum number of messages per second that can be sent to the room (by all clients). Default: 10.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maximumMessageRatePerSecond")]
    public int? MaximumMessageRatePerSecond { get; init; }

    /// <summary>
    /// Maximum number of characters in a single message. Messages are expected to be UTF-8 encoded and this limit applies specifically to rune/code-point count, not number of bytes. Default: 500.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maximumMessageLength")]
    public int? MaximumMessageLength { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("messageReviewHandler")]
    public MessageReviewHandler? MessageReviewHandler { get; init; }

    /// <summary>
    /// Tags to attach to the resource. Array of maps, each of the form string:string (key:value). See Best practices and strategies in Tagging Amazon Web Services Resources and Tag Editor for details, including restrictions that apply to tags and "Tag naming limits and requirements"; Amazon IVS Chat has no constraints beyond what is documented there.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Array of logging-configuration identifiers attached to the room.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("loggingConfigurationIdentifiers")]
    public IReadOnlyList<string>? LoggingConfigurationIdentifiers { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateRoomRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && MaximumMessageRatePerSecond.ValueEquals(other.MaximumMessageRatePerSecond)
            && MaximumMessageLength.ValueEquals(other.MaximumMessageLength)
            && MessageReviewHandler.ValueEquals(other.MessageReviewHandler)
            && Tags.ValueEquals(other.Tags)
            && LoggingConfigurationIdentifiers.ValueEquals(other.LoggingConfigurationIdentifiers)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(MaximumMessageRatePerSecond);
        hash.AddValue(MaximumMessageLength);
        hash.AddValue(MessageReviewHandler);
        hash.AddValue(Tags);
        hash.AddValue(LoggingConfigurationIdentifiers);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
