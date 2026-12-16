<!-- Generated file — do not edit; regenerated with the SDK. -->

# Putmetadata — operations

Accessor: `client.Putmetadata` · Source: `src/AmazonInteractiveVideoService/Api/Putmetadata.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### PutMetadata

- **Auth**: `options.Sigv4`
- **Signature**: `PutMetadata(PutMetadataOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, PutMetadataError>> PutMetadataAsResult(PutMetadataOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetChannelNotBroadcasting([NotNullWhen(true)] out ChannelNotBroadcasting? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutMetadataOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Putmetadata/PutMetadataOperationRequest.cs` |
| `PutMetadataRequest` | `src/AmazonInteractiveVideoService/Models/PutMetadataRequest.cs` |
| `PutMetadataError` | `src/AmazonInteractiveVideoService/Errors/PutMetadataError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ChannelNotBroadcasting` | `src/AmazonInteractiveVideoService/Models/ChannelNotBroadcasting.cs` |
| `ThrottlingException` | `src/AmazonInteractiveVideoService/Models/ThrottlingException.cs` |

