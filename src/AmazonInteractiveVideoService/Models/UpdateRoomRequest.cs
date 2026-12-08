using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Extensions;
using AmazonInteractiveVideoService.Core.Models;

namespace AmazonInteractiveVideoService.Models;

public record UpdateRoomRequest
{
    /// <summary>
    /// Identifier of the room to be updated. Currently this must be an ARN.
    /// </summary>
    [JsonPropertyName("identifier")]
    public required string Identifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    /// The maximum number of characters in a single message. Messages are expected to be UTF-8 encoded and this limit applies specifically to rune/code-point count, not number of bytes. Default: 500.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maximumMessageLength")]
    public int? MaximumMessageLength { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("messageReviewHandler")]
    public MessageReviewHandler? MessageReviewHandler { get; init; }

    /// <summary>
    /// Array of logging-configuration identifiers attached to the room.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("loggingConfigurationIdentifiers")]
    public IReadOnlyList<string>? LoggingConfigurationIdentifiers { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateRoomRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Identifier.ValueEquals(other.Identifier)
            && Name.ValueEquals(other.Name)
            && MaximumMessageRatePerSecond.ValueEquals(other.MaximumMessageRatePerSecond)
            && MaximumMessageLength.ValueEquals(other.MaximumMessageLength)
            && MessageReviewHandler.ValueEquals(other.MessageReviewHandler)
            && LoggingConfigurationIdentifiers.ValueEquals(other.LoggingConfigurationIdentifiers)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Identifier);
        hash.AddValue(Name);
        hash.AddValue(MaximumMessageRatePerSecond);
        hash.AddValue(MaximumMessageLength);
        hash.AddValue(MessageReviewHandler);
        hash.AddValue(LoggingConfigurationIdentifiers);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
