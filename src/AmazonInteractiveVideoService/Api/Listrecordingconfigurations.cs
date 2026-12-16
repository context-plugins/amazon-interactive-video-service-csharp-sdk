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
using AmazonInteractiveVideoService.Requests.Listrecordingconfigurations;

namespace AmazonInteractiveVideoService.Api;

public sealed class Listrecordingconfigurations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Listrecordingconfigurations(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// List Recording Configurations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListRecordingConfigurationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListRecordingConfigurationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets summary information about all recording configurations in your account, in the Amazon Web Services region where the API request is processed.
    /// </remarks>
    public Task<ListRecordingConfigurationsResponse> ListRecordingConfigurations(ListRecordingConfigurationsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ListRecordingConfigurations"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListRecordingConfigurationsResponse>(),
            ListRecordingConfigurationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Recording Configurations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListRecordingConfigurationsResponse"/> of <see cref="ListRecordingConfigurationsError"/> instance.</returns>
    /// <remarks>
    /// Gets summary information about all recording configurations in your account, in the Amazon Web Services region where the API request is processed.
    /// </remarks>
    public Task<ApiResult<ListRecordingConfigurationsResponse, ListRecordingConfigurationsError>> ListRecordingConfigurationsAsResult(ListRecordingConfigurationsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/ListRecordingConfigurations"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListRecordingConfigurationsResponse>(),
            ListRecordingConfigurationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
