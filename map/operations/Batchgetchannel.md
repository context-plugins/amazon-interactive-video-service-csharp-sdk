<!-- Generated file — do not edit; regenerated with the SDK. -->

# Batchgetchannel — operations

Accessor: `client.Batchgetchannel` · Source: `src/AmazonInteractiveVideoService/Api/Batchgetchannel.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchGetChannel

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetChannel(BatchGetChannelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BatchGetChannelResponse`
- **Result**: `Task<ApiResult<BatchGetChannelResponse, BatchGetChannelError>> BatchGetChannelAsResult(BatchGetChannelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchGetChannelError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetServiceUnavailable([NotNullWhen(true)] out ServiceUnavailable? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetChannelOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Batchgetchannel/BatchGetChannelOperationRequest.cs` |
| `BatchGetChannelRequest` | `src/AmazonInteractiveVideoService/Models/BatchGetChannelRequest.cs` |
| `BatchGetChannelResponse` | `src/AmazonInteractiveVideoService/Models/BatchGetChannelResponse.cs` |
| `BatchGetChannelError` | `src/AmazonInteractiveVideoService/Errors/BatchGetChannelError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ServiceUnavailable` | `src/AmazonInteractiveVideoService/Models/ServiceUnavailable.cs` |

