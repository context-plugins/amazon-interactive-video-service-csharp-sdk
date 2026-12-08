using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonInteractiveVideoService.Core;
using AmazonInteractiveVideoService.Core.Exceptions;
using AmazonInteractiveVideoService.Core.Models;
using AmazonInteractiveVideoService.Core.Request;
using AmazonInteractiveVideoService.Core.Response;
using AmazonInteractiveVideoService.Errors;
using AmazonInteractiveVideoService.Models;
using AmazonInteractiveVideoService.Requests.Getstreamsession;

namespace AmazonInteractiveVideoService.Api;

public sealed class Getstreamsession
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Getstreamsession(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Stream Session
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetStreamSessionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetStreamSessionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets metadata on a specified stream.
    /// </remarks>
    public Task<GetStreamSessionResponse> GetStreamSession(GetStreamSessionOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/GetStreamSession"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetStreamSessionResponse>(),
            GetStreamSessionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
