using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the GetFailoverSlateConfiguration operation.
/// </summary>
public sealed record GetFailoverSlateConfigurationOperationRequest
{
    public GetFailoverSlateConfigurationRequest? Body { get; init; }
}
