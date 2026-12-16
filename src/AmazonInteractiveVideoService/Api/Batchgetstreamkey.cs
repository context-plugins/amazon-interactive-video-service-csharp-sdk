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
using AmazonInteractiveVideoService.Requests.Batchgetstreamkey;

namespace AmazonInteractiveVideoService.Api;

public sealed class Batchgetstreamkey
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Batchgetstreamkey(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Batch Get Stream Key
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchGetStreamKeyResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchGetStreamKeyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Performs GetStreamKey on multiple ARNs simultaneously.
    /// </remarks>
    public Task<BatchGetStreamKeyResponse> BatchGetStreamKey(BatchGetStreamKeyOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/BatchGetStreamKey"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchGetStreamKeyResponse>(),
            BatchGetStreamKeyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Get Stream Key
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BatchGetStreamKeyResponse"/> of <see cref="BatchGetStreamKeyError"/> instance.</returns>
    /// <remarks>
    /// Performs GetStreamKey on multiple ARNs simultaneously.
    /// </remarks>
    public Task<ApiResult<BatchGetStreamKeyResponse, BatchGetStreamKeyError>> BatchGetStreamKeyAsResult(BatchGetStreamKeyOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/BatchGetStreamKey"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchGetStreamKeyResponse>(),
            BatchGetStreamKeyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
