using System;
using System.Text.Json.Serialization;
using AmazonInteractiveVideoService.Core.Models;

namespace AmazonInteractiveVideoService.Models;

public record UpdateFailoverSlateConfigurationRequest
{
    /// <summary>
    /// ARN of the failover slate configuration to be updated.
    /// </summary>
    [JsonPropertyName("arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Failover-slate-configuration name. The value does not need to be unique.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// Number of seconds of ingest interruption before the failover slate activates. Default: 3.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("activationThresholdSeconds")]
    public int? ActivationThresholdSeconds { get; init; }

    /// <summary>
    /// Minimum number of seconds that the failover slate displays after activation. Default: 3.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("minSlateDisplaySeconds")]
    public int? MinSlateDisplaySeconds { get; init; }

    /// <summary>
    /// Maximum number of seconds that the failover slate displays. Default: 60.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxSlateDisplaySeconds")]
    public int? MaxSlateDisplaySeconds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
