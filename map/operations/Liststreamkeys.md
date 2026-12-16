<!-- Generated file — do not edit; regenerated with the SDK. -->

# Liststreamkeys — operations

Accessor: `client.Liststreamkeys` · Source: `src/AmazonInteractiveVideoService/Api/Liststreamkeys.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListStreamKeys

- **Auth**: `options.Sigv4`
- **Signature**: `ListStreamKeys(ListStreamKeysOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListStreamKeysResponse`
- **Result**: `Task<ApiResult<ListStreamKeysResponse, ListStreamKeysError>> ListStreamKeysAsResult(ListStreamKeysOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListStreamKeysError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListStreamKeysOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Liststreamkeys/ListStreamKeysOperationRequest.cs` |
| `ListStreamKeysRequest` | `src/AmazonInteractiveVideoService/Models/ListStreamKeysRequest.cs` |
| `ListStreamKeysResponse` | `src/AmazonInteractiveVideoService/Models/ListStreamKeysResponse.cs` |
| `ListStreamKeysError` | `src/AmazonInteractiveVideoService/Errors/ListStreamKeysError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/ResourceNotFoundException.cs` |

