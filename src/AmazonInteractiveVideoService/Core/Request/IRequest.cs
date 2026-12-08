using System.Net.Http;

namespace AmazonInteractiveVideoService.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
