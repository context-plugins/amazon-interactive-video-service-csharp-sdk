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
using AmazonInteractiveVideoService.Requests.Batchstartviewersessionrevocation;

namespace AmazonInteractiveVideoService.Api;

public sealed class Batchstartviewersessionrevocation
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Batchstartviewersessionrevocation(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Batch Start Viewer Session Revocation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchStartViewerSessionRevocationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchStartViewerSessionRevocationApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Performs StartViewerSessionRevocation on multiple channel ARN and viewer ID pairs simultaneously.
    /// </remarks>
    public Task<BatchStartViewerSessionRevocationResponse> BatchStartViewerSessionRevocation(BatchStartViewerSessionRevocationOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/BatchStartViewerSessionRevocation"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchStartViewerSessionRevocationResponse>(),
            BatchStartViewerSessionRevocationApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Start Viewer Session Revocation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BatchStartViewerSessionRevocationResponse"/> of <see cref="BatchStartViewerSessionRevocationApiError"/> instance.</returns>
    /// <remarks>
    /// Performs StartViewerSessionRevocation on multiple channel ARN and viewer ID pairs simultaneously.
    /// </remarks>
    public Task<ApiResult<BatchStartViewerSessionRevocationResponse, BatchStartViewerSessionRevocationApiError>> BatchStartViewerSessionRevocationAsResult(BatchStartViewerSessionRevocationOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/BatchStartViewerSessionRevocation"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchStartViewerSessionRevocationResponse>(),
            BatchStartViewerSessionRevocationApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
