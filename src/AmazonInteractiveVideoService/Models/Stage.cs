using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Extensions;
using AmazonInteractiveVideoService.Core.Models;

namespace AmazonInteractiveVideoService.Models;

public record Stage
{
    /// <summary>
    /// Stage ARN.
    /// </summary>
    [JsonPropertyName("arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Stage name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// ID of the active session within the stage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("activeSessionId")]
    public string? ActiveSessionId { get; init; }

    /// <summary>
    /// Tags attached to the resource. Array of maps, each of the form string:string (key:value). See Best practices and strategies in Tagging AWS Resources and Tag Editor for details, including restrictions that apply to tags and "Tag naming limits and requirements"; Amazon IVS has no constraints on tags beyond what is documented there.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoParticipantRecordingConfiguration")]
    public AutoParticipantRecordingConfiguration? AutoParticipantRecordingConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endpoints")]
    public StageEndpoints? Endpoints { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Stage? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Arn.ValueEquals(other.Arn)
            && Name.ValueEquals(other.Name)
            && ActiveSessionId.ValueEquals(other.ActiveSessionId)
            && Tags.ValueEquals(other.Tags)
            && AutoParticipantRecordingConfiguration.ValueEquals(other.AutoParticipantRecordingConfiguration)
            && Endpoints.ValueEquals(other.Endpoints)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Arn);
        hash.AddValue(Name);
        hash.AddValue(ActiveSessionId);
        hash.AddValue(Tags);
        hash.AddValue(AutoParticipantRecordingConfiguration);
        hash.AddValue(Endpoints);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
