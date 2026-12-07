using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MindbodyPublicApi.Core;
using MindbodyPublicApi.Core.ErrorResponse;
using MindbodyPublicApi.Core.Exceptions;
using MindbodyPublicApi.Core.Models;
using MindbodyPublicApi.Core.Request;
using MindbodyPublicApi.Core.Response;
using MindbodyPublicApi.Models;
using MindbodyPublicApi.Requests.PickASpot;

namespace MindbodyPublicApi.Api;

public sealed class PickASpot
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal PickASpot(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Creates a spot reservation for a given pick-a-spot class. The actual class visit must be created prior to calling this endpoint.
    /// A user token is required for this endpoint.
    ///
    /// Sample request:
    ///
    ///     POST /pickaspot/v1/reservation
    ///     {
    ///         "SiteId": -1147483363,
    ///         "LocationId": 1,
    ///         "ClassId": "64b14ac8c20ae8f0afd2d409",
    ///         "ReservationExternalId": "44724", // this is a Visit.Id and should be linked to a specific class visit
    ///         "MemberExternalId": "100000136", // this is Client's UniqueId
    ///         "SpotNumber": "5",
    ///         "ReservationDisplayName": "ReservationDisplayName", // optional
    ///         "ReservationType": "Member", // optional. Can be Member, Guest, Instructor, FamilyMember,
    ///         "AutoConfirm": false, // optional. Default: false
    ///         "AutoAssignSpot": false // optional. It will override the "SpotNumber" passed and auto assign one. Default: false
    ///     }
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateReservationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<CreateReservationResponse> CreateReservation(CreateReservationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/pickaspot/v1/reservation/{pathInfo}"),
            [new TemplateParam("version", request.Version), new TemplateParam("pathInfo", request.PathInfo)],
            [],
            [
                new HeaderParam("siteId", request.SiteId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<CreateReservationResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// A user token is required for this endpoint.
    /// This endpoint deletes a single reservation.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="HttpContentModel"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<HttpContentModel> DeleteReservation(DeleteReservationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/pickaspot/v1/reservation/{pathInfo}"),
            [new TemplateParam("version", request.Version), new TemplateParam("pathInfo", request.PathInfo)],
            [],
            [
                new HeaderParam("siteId", request.SiteId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<HttpContentModel>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a class filtered by classId.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetPickASpotClassResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<GetPickASpotClassResponse> GetClass(GetClassRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/pickaspot/v1/class/{classId}"),
            [new TemplateParam("version", request.Version), new TemplateParam("classId", request.ClassId)],
            [],
            [new HeaderParam("siteId", request.SiteId), new HeaderParam("authorization", request.Authorization)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetPickASpotClassResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// This endpoint supports pagination. See Pagination object for a description.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetPickASpotClassResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<GetPickASpotClassResponse> GetClassList(GetClassListRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/pickaspot/v1/class"),
            [new TemplateParam("version", request.Version)],
            [],
            [new HeaderParam("siteId", request.SiteId), new HeaderParam("authorization", request.Authorization)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetPickASpotClassResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieves reservation for Pick a Spot.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetReservationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<GetReservationResponse> GetReservation(GetReservationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/pickaspot/v1/reservation/{pathInfo}"),
            [new TemplateParam("version", request.Version), new TemplateParam("pathInfo", request.PathInfo)],
            [],
            [new HeaderParam("siteId", request.SiteId), new HeaderParam("authorization", request.Authorization)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetReservationResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// A user token is required for this endpoint.
    /// This endpoint updates a single reservation.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateReservationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<UpdateReservationResponse> UpdateReservation(UpdateReservationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/pickaspot/v1/reservation/{pathInfo}"),
            [new TemplateParam("version", request.Version), new TemplateParam("pathInfo", request.PathInfo)],
            [],
            [
                new HeaderParam("siteId", request.SiteId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<UpdateReservationResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);
}
