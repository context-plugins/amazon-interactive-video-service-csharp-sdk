using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Extensions;
using AmazonInteractiveVideoService.Core.Models;

namespace AmazonInteractiveVideoService.Models;

public record ParticipantToken
{
    /// <summary>
    /// Unique identifier for this participant token, assigned by IVS.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("participantId")]
    public string? ParticipantId { get; init; }

    /// <summary>
    /// The issued client token, encrypted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("token")]
    public string? Token { get; init; }

    /// <summary>
    /// Customer-assigned name to help identify the token; this can be used to link a participant to a user in the customer’s own systems. This can be any UTF-8 encoded text. This field is exposed to all stage participants and should not be used for personally identifying, confidential, or sensitive information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userId")]
    public string? UserId { get; init; }

    /// <summary>
    /// Application-provided attributes to encode into the token and attach to a stage. Map keys and values can contain UTF-8 encoded text. The maximum length of this field is 1 KB total. This field is exposed to all stage participants and should not be used for personally identifying, confidential, or sensitive information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attributes")]
    public IReadOnlyDictionary<string, string>? Attributes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Duration (in minutes), after which the participant token expires. Default: 720 (12 hours).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("duration")]
    public int? Duration { get; init; }

    /// <summary>
    /// Set of capabilities that the user is allowed to perform in the stage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("capabilities")]
    public IReadOnlyList<string>? Capabilities { get; init; }

    /// <summary>
    /// ISO 8601 timestamp (returned as a string) for when this token expires.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expirationTime")]
    public DateTimeOffset? ExpirationTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ParticipantToken? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ParticipantId.ValueEquals(other.ParticipantId)
            && Token.ValueEquals(other.Token)
            && UserId.ValueEquals(other.UserId)
            && Attributes.ValueEquals(other.Attributes)
            && Duration.ValueEquals(other.Duration)
            && Capabilities.ValueEquals(other.Capabilities)
            && ExpirationTime.ValueEquals(other.ExpirationTime)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ParticipantId);
        hash.AddValue(Token);
        hash.AddValue(UserId);
        hash.AddValue(Attributes);
        hash.AddValue(Duration);
        hash.AddValue(Capabilities);
        hash.AddValue(ExpirationTime);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
