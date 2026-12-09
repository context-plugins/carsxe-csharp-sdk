<!-- Generated file — do not edit; regenerated with the SDK. -->

# YearMakeModel — operations

Accessor: `client.YearMakeModel` · Source: `src/Carsxe/Api/YearMakeModel.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DecodeObdCode

- **Auth**: `options.ApiKeyQuery` OR `options.X402Payment` OR anonymous
- **Signature**: `DecodeObdCode(DecodeObdCodeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Code`
- **Query params (wire ← C#)**: `code` ← `Code`
- **Returns**: `ObdcodesdecoderResponse`
- **Error**: `ApiException<DecodeObdCodeError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 404] · `TryGetUsageLimitError([NotNullWhen(true)] out UsageLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DecodeObdCodeRequest` | `src/Carsxe/Requests/YearMakeModel/DecodeObdCodeRequest.cs` |
| `ObdcodesdecoderResponse` | `src/Carsxe/Models/ObdcodesdecoderResponse.cs` |
| `DecodeObdCodeError` | `src/Carsxe/Errors/DecodeObdCodeError.cs` |
| `Error` | `src/Carsxe/Models/Error.cs` |
| `UsageLimitError` | `src/Carsxe/Models/UsageLimitError.cs` |

### GetYearMakeModel

- **Auth**: `options.ApiKeyQuery` OR `options.X402Payment` OR anonymous
- **Signature**: `GetYearMakeModel(GetYearMakeModelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Year`, `Make`, `Model`
- **Query params (wire ← C#)**: `year` ← `Year`, `make` ← `Make`, `model` ← `Model`, `trim` ← `Trim`, `allTrimOptions` ← `AllTrimOptions`
- **Returns**: `V1YmmResponse`
- **Error**: `ApiException<GetYearMakeModelError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 404, 500] · `TryGetUsageLimitError([NotNullWhen(true)] out UsageLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetYearMakeModelRequest` | `src/Carsxe/Requests/YearMakeModel/GetYearMakeModelRequest.cs` |
| `DeepdataGetYearMakeModel` | `src/Carsxe/Models/Enums/DeepdataGetYearMakeModel.cs` |
| `V1YmmResponse` | `src/Carsxe/Models/V1YmmResponse.cs` |
| `GetYearMakeModelError` | `src/Carsxe/Errors/GetYearMakeModelError.cs` |
| `Error` | `src/Carsxe/Models/Error.cs` |
| `UsageLimitError` | `src/Carsxe/Models/UsageLimitError.cs` |

### GetYearMakeModelOptions

- **Auth**: `options.ApiKeyQuery` OR `options.X402Payment` OR anonymous
- **Signature**: `GetYearMakeModelOptions(GetYearMakeModelOptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `dimension` ← `Dimension`, `year` ← `Year`, `make` ← `Make`, `model` ← `Model`, `trim` ← `Trim`
- **Returns**: `V1YmmOptionsResponse`
- **Error**: `ApiException<GetYearMakeModelOptionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 500] · `TryGetUsageLimitError([NotNullWhen(true)] out UsageLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetYearMakeModelOptionsRequest` | `src/Carsxe/Requests/YearMakeModel/GetYearMakeModelOptionsRequest.cs` |
| `DimensionGetYearMakeModelOptions` | `src/Carsxe/Models/Enums/DimensionGetYearMakeModelOptions.cs` |
| `V1YmmOptionsResponse` | `src/Carsxe/Models/V1YmmOptionsResponse.cs` |
| `GetYearMakeModelOptionsError` | `src/Carsxe/Errors/GetYearMakeModelOptionsError.cs` |
| `Error` | `src/Carsxe/Models/Error.cs` |
| `UsageLimitError` | `src/Carsxe/Models/UsageLimitError.cs` |

