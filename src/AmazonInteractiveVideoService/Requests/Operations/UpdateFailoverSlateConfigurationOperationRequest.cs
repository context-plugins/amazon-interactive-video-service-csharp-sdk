using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the UpdateFailoverSlateConfiguration operation.
/// </summary>
public sealed record UpdateFailoverSlateConfigurationOperationRequest
{
    public UpdateFailoverSlateConfigurationRequest? Body { get; init; }
}
