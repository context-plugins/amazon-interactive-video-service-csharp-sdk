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
using AmazonInteractiveVideoService.Requests.Liststreams;

namespace AmazonInteractiveVideoService.Api;

public sealed class Liststreams
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Liststreams(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// List Streams
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListStreamsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListStreamsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets summary information about live streams in your account, in the Amazon Web Services region where the API request is processed.
    /// </remarks>
    public Task<ListStreamsResponse> ListStreams(ListStreamsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ListStreams"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListStreamsResponse>(),
            ListStreamsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Streams
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListStreamsResponse"/> of <see cref="ListStreamsError"/> instance.</returns>
    /// <remarks>
    /// Gets summary information about live streams in your account, in the Amazon Web Services region where the API request is processed.
    /// </remarks>
    public Task<ApiResult<ListStreamsResponse, ListStreamsError>> ListStreamsAsResult(ListStreamsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/ListStreams"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListStreamsResponse>(),
            ListStreamsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
