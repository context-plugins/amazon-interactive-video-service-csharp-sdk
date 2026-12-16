<!-- Generated file — do not edit; regenerated with the SDK. -->

# Createstreamkey — operations

Accessor: `client.Createstreamkey` · Source: `src/AmazonInteractiveVideoService/Api/Createstreamkey.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateStreamKey

- **Auth**: `options.Sigv4`
- **Signature**: `CreateStreamKey(CreateStreamKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateStreamKeyResponse`
- **Result**: `Task<ApiResult<CreateStreamKeyResponse, CreateStreamKeyError>> CreateStreamKeyAsResult(CreateStreamKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateStreamKeyError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateStreamKeyOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Createstreamkey/CreateStreamKeyOperationRequest.cs` |
| `CreateStreamKeyRequest` | `src/AmazonInteractiveVideoService/Models/CreateStreamKeyRequest.cs` |
| `CreateStreamKeyResponse` | `src/AmazonInteractiveVideoService/Models/CreateStreamKeyResponse.cs` |
| `CreateStreamKeyError` | `src/AmazonInteractiveVideoService/Errors/CreateStreamKeyError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonInteractiveVideoService/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/ResourceNotFoundException.cs` |

