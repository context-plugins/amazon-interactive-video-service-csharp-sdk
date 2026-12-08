using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Extensions;
using AmazonInteractiveVideoService.Core.Models;

namespace AmazonInteractiveVideoService.Models;

public record ListAdConfigurationsResponse
{
    /// <summary>
    /// List of the matching ad configurations.
    /// </summary>
    [JsonPropertyName("adConfigurations")]
    public required IReadOnlyList<AdConfigurationSummary> AdConfigurations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// If there are more ad configurations than maxResults, use nextToken in the request to get the next set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListAdConfigurationsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AdConfigurations.ValueEquals(other.AdConfigurations)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AdConfigurations);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
