<!-- Generated file — do not edit; regenerated with the SDK. -->

# Liststreamsessions — operations

Accessor: `client.Liststreamsessions` · Source: `src/AmazonInteractiveVideoService/Api/Liststreamsessions.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListStreamSessions

- **Auth**: `options.Sigv4`
- **Signature**: `ListStreamSessions(ListStreamSessionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListStreamSessionsResponse`
- **Result**: `Task<ApiResult<ListStreamSessionsResponse, ListStreamSessionsError>> ListStreamSessionsAsResult(ListStreamSessionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListStreamSessionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListStreamSessionsOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Liststreamsessions/ListStreamSessionsOperationRequest.cs` |
| `ListStreamSessionsRequest` | `src/AmazonInteractiveVideoService/Models/ListStreamSessionsRequest.cs` |
| `ListStreamSessionsResponse` | `src/AmazonInteractiveVideoService/Models/ListStreamSessionsResponse.cs` |
| `ListStreamSessionsError` | `src/AmazonInteractiveVideoService/Errors/ListStreamSessionsError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/ResourceNotFoundException.cs` |

