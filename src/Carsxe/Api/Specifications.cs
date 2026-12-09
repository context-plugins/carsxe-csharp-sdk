using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Carsxe.Core;
using Carsxe.Core.Authentication;
using Carsxe.Core.Exceptions;
using Carsxe.Core.Models;
using Carsxe.Core.Request;
using Carsxe.Core.Response;
using Carsxe.Errors;
using Carsxe.Models;
using Carsxe.Requests.Specifications;

namespace Carsxe.Api;

/// <summary>
/// VIN decoding and vehicle specifications
/// </summary>
public sealed class Specifications
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Specifications(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// getInternationalVinDecoder
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V1InternationalVinDecoderResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetInternationalVinDecoderError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Decode a non-US (international) VIN into vehicle attributes.
    /// </remarks>
    public Task<V1InternationalVinDecoderResponse> GetInternationalVinDecoder(GetInternationalVinDecoderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/international-vin-decoder"),
            [],
            [new Param("vin", request.Vin)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<V1InternationalVinDecoderResponse>(),
            GetInternationalVinDecoderError.Response,
            AuthScheme.Any(_auth.ApiKeyQuery, _auth.X402Payment).OrAnonymous(),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// getVehicleSpecs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SpecsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetVehicleSpecsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Decode a 17-character VIN and return detailed vehicle specifications,
    /// including attributes, colors, equipment and warranties. If the VIN
    /// cannot be decoded, an International VIN decoding check is run as a
    /// fallback unless <c>disableIntVINDecoding=1</c> is set.
    /// </remarks>
    public Task<SpecsResponse> GetVehicleSpecs(GetVehicleSpecsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/specs"),
            [],
            [
                new Param("vin", request.Vin),
                new Param("format", request.Format),
                new Param("deepdata", request.Deepdata),
                new Param("disableIntVINDecoding", request.DisableIntVinDecoding),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<SpecsResponse>(),
            GetVehicleSpecsError.Response,
            AuthScheme.Any(_auth.ApiKeyQuery, _auth.X402Payment).OrAnonymous(),
            requestOptions,
            cancellationToken);
}
