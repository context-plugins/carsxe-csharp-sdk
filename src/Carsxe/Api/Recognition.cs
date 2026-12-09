using System;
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
using Carsxe.Requests.Recognition;

namespace Carsxe.Api;

/// <summary>
/// Plate and VIN recognition from images
/// </summary>
public sealed class Recognition
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Recognition(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// recognizePlate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PlaterecognitionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RecognizePlateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Extract a license plate number from an image of a vehicle. Send a JSON body containing an <c>image_url</c> field with a URL to the image.
    /// </remarks>
    public Task<PlaterecognitionResponse> RecognizePlate(RecognizePlateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/platerecognition"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PlaterecognitionResponse>(),
            RecognizePlateError.Response,
            AuthScheme.Any(_auth.ApiKeyQuery, _auth.X402Payment).OrAnonymous(),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// vinOcr
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V1VinocrResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="VinOcrError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Extract a VIN from a photo. Send a JSON body containing an <c>image_url</c> field with either a URL to an image or a base64-encoded image string.
    /// </remarks>
    public Task<V1VinocrResponse> VinOcr(VinOcrRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/vinocr"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<V1VinocrResponse>(),
            VinOcrError.Response,
            AuthScheme.Any(_auth.ApiKeyQuery, _auth.X402Payment).OrAnonymous(),
            requestOptions,
            cancellationToken);
}
