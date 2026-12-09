<!-- Generated file — do not edit; regenerated with the SDK. -->

# PlateDecoder — operations

Accessor: `client.PlateDecoder` · Source: `src/Carsxe/Api/PlateDecoder.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DecodePlate

- **Auth**: `options.ApiKeyQuery` OR `options.X402Payment` OR anonymous
- **Signature**: `DecodePlate(DecodePlateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Plate`, `State`
- **Query params (wire ← C#)**: `plate` ← `Plate`, `state` ← `State`, `country` ← `Country`, `format` ← `Format`
- **Returns**: `PlatedecoderResponse`
- **Error**: `ApiException<DecodePlateError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 404, 502, 504] · `TryGetUsageLimitError([NotNullWhen(true)] out UsageLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DecodePlateRequest` | `src/Carsxe/Requests/PlateDecoder/DecodePlateRequest.cs` |
| `FormatVariantJgsrfi` | `src/Carsxe/Models/Enums/FormatVariantJgsrfi.cs` |
| `PlatedecoderResponse` | `src/Carsxe/Models/PlatedecoderResponse.cs` |
| `DecodePlateError` | `src/Carsxe/Errors/DecodePlateError.cs` |
| `Error` | `src/Carsxe/Models/Error.cs` |
| `UsageLimitError` | `src/Carsxe/Models/UsageLimitError.cs` |

### DecodePlateV2

- **Auth**: `options.ApiKeyQuery` OR `options.X402Payment` OR anonymous
- **Signature**: `DecodePlateV2(DecodePlateV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Plate`
- **Query params (wire ← C#)**: `plate` ← `Plate`, `country` ← `Country`, `state` ← `State`, `district` ← `District`, `require_vin` ← `RequireVin`
- **Returns**: `V2PlatedecoderResponse`
- **Error**: `ApiException<DecodePlateV2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 404] · `TryGetUsageLimitError([NotNullWhen(true)] out UsageLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DecodePlateV2Request` | `src/Carsxe/Requests/PlateDecoder/DecodePlateV2Request.cs` |
| `V2PlatedecoderResponse` | `src/Carsxe/Models/V2PlatedecoderResponse.cs` |
| `DecodePlateV2Error` | `src/Carsxe/Errors/DecodePlateV2Error.cs` |
| `Error` | `src/Carsxe/Models/Error.cs` |
| `UsageLimitError` | `src/Carsxe/Models/UsageLimitError.cs` |

### DecodeUsPlate

- **Auth**: `options.ApiKeyQuery` OR `options.X402Payment` OR anonymous
- **Signature**: `DecodeUsPlate(DecodeUsPlateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Plate`, `State`
- **Query params (wire ← C#)**: `plate` ← `Plate`, `state` ← `State`, `decodeVIN` ← `DecodeVin`
- **Returns**: `V1UsPlatedecoderResponse`
- **Error**: `ApiException<DecodeUsPlateError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 404, 500] · `TryGetUsageLimitError([NotNullWhen(true)] out UsageLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DecodeUsPlateRequest` | `src/Carsxe/Requests/PlateDecoder/DecodeUsPlateRequest.cs` |
| `DecodeVinDecodeUsPlate` | `src/Carsxe/Models/Enums/DecodeVinDecodeUsPlate.cs` |
| `V1UsPlatedecoderResponse` | `src/Carsxe/Models/V1UsPlatedecoderResponse.cs` |
| `DecodeUsPlateError` | `src/Carsxe/Errors/DecodeUsPlateError.cs` |
| `Error` | `src/Carsxe/Models/Error.cs` |
| `UsageLimitError` | `src/Carsxe/Models/UsageLimitError.cs` |

