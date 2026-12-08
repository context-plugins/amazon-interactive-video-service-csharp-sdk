using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Extensions;
using AmazonInteractiveVideoService.Core.Models;

namespace AmazonInteractiveVideoService.Models;

public record BatchStartViewerSessionRevocationRequest
{
    /// <summary>
    /// Array of viewer sessions, one per channel-ARN and viewer-ID pair.
    /// </summary>
    [JsonPropertyName("viewerSessions")]
    public required IReadOnlyList<BatchStartViewerSessionRevocationViewerSession> ViewerSessions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchStartViewerSessionRevocationRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ViewerSessions.ValueEquals(other.ViewerSessions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ViewerSessions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
