<!-- Generated file — do not edit; regenerated with the SDK. -->

# Images — operations

Accessor: `client.Images` · Source: `src/Carsxe/Api/Images.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetVehicleImages

- **Auth**: `options.ApiKeyQuery` OR `options.X402Payment` OR anonymous
- **Signature**: `GetVehicleImages(GetVehicleImagesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Make`, `Model`
- **Query params (wire ← C#)**: `make` ← `Make`, `model` ← `Model`, `year` ← `Year`, `trim` ← `Trim`, `color` ← `Color`, `transparent` ← `Transparent`, `angle` ← `Angle`, `photoType` ← `PhotoType`, `size` ← `Size`, `license` ← `License`, `format` ← `Format`
- **Returns**: `ImagesResponse`
- **Error**: `ApiException<GetVehicleImagesError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [401, 404, 500] · `TryGetUsageLimitError([NotNullWhen(true)] out UsageLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetVehicleImagesRequest` | `src/Carsxe/Requests/Images/GetVehicleImagesRequest.cs` |
| `AngleGetVehicleImages` | `src/Carsxe/Models/Enums/AngleGetVehicleImages.cs` |
| `PhotoTypeGetVehicleImages` | `src/Carsxe/Models/Enums/PhotoTypeGetVehicleImages.cs` |
| `SizeGetVehicleImages` | `src/Carsxe/Models/Enums/SizeGetVehicleImages.cs` |
| `LicenseGetVehicleImages` | `src/Carsxe/Models/Enums/LicenseGetVehicleImages.cs` |
| `FormatVariantJgsrfi` | `src/Carsxe/Models/Enums/FormatVariantJgsrfi.cs` |
| `ImagesResponse` | `src/Carsxe/Models/ImagesResponse.cs` |
| `GetVehicleImagesError` | `src/Carsxe/Errors/GetVehicleImagesError.cs` |
| `Error` | `src/Carsxe/Models/Error.cs` |
| `UsageLimitError` | `src/Carsxe/Models/UsageLimitError.cs` |

