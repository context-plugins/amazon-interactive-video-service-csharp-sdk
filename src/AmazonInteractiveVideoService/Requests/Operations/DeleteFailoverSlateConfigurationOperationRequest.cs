using AmazonInteractiveVideoService.Models;

namespace AmazonInteractiveVideoService.Requests.Operations;

/// <summary>
/// The inputs of the DeleteFailoverSlateConfiguration operation.
/// </summary>
public sealed record DeleteFailoverSlateConfigurationOperationRequest
{
    public DeleteFailoverSlateConfigurationRequest? Body { get; init; }
}
