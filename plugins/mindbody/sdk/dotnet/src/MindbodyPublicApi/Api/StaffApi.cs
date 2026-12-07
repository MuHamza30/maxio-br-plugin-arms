using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MindbodyPublicApi.Core;
using MindbodyPublicApi.Core.ErrorResponse;
using MindbodyPublicApi.Core.Exceptions;
using MindbodyPublicApi.Core.Extensions;
using MindbodyPublicApi.Core.Models;
using MindbodyPublicApi.Core.Request;
using MindbodyPublicApi.Core.Response;
using MindbodyPublicApi.Models;
using MindbodyPublicApi.Requests.StaffApi;

namespace MindbodyPublicApi.Api;

public sealed class StaffApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal StaffApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Creates a new staff member record at the specified business. The <c>FirstName</c> and <c>LastName</c> parameters are always required for this request.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AddStaffResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<AddStaffResponse> AddStaff(AddStaffOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/staff/addstaff"),
            [new TemplateParam("version", request.Version)],
            [],
            [
                new HeaderParam("siteId", request.SiteId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AddStaffResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Enables to add staff availability or unavailability for a given staff member.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task AddStaffAvailability(AddStaffAvailabilityOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/staff/staffavailability"),
            [new TemplateParam("version", request.Version)],
            [],
            [
                new HeaderParam("siteId", request.SiteId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            VoidResponse.Instance,
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Assigns a staff member to an appointment session type with staff specific properties such as time length and pay rate. A staff user token must be included with staff assigned the ManageStaffPayRates permission.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AssignStaffSessionTypeResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<AssignStaffSessionTypeResponse> AssignStaffSessionType(AssignStaffSessionTypeOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/staff/assignsessiontype"),
            [new TemplateParam("version", request.Version)],
            [],
            [
                new HeaderParam("siteId", request.SiteId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AssignStaffSessionTypeResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// This endpoint returns the basic details of the staffs that are marked as sales reps.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetSalesRepsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<GetSalesRepsResponse> GetSalesReps(GetSalesRepsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/staff/salesreps"),
            [new TemplateParam("version", request.Version)],
            [
                new Param("request.activeOnly", request.RequestActiveOnly),
                new Param("request.limit", request.RequestLimit),
                new Param("request.offset", request.RequestOffset),
                new Param("request.salesRepNumbers", request.RequestSalesRepNumbers),
            ],
            [new HeaderParam("siteId", request.SiteId), new HeaderParam("authorization", request.Authorization)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetSalesRepsResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// When a user token is not passed with the request or the passed user token has insufficient viewing permissions, only the following staff data is returned in the response:
    ///
    /// * FirstName
    /// * LastName
    /// * Id
    /// * Bio
    /// * DisplayName
    /// * ImageUrl
    /// * EmpID
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetStaffResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<GetStaffResponse> GetStaff(GetStaffOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/staff/staff"),
            [new TemplateParam("version", request.Version)],
            [
                new Param("request.filters", request.RequestFilters),
                new Param("request.includeInactive", request.RequestIncludeInactive),
                new Param("request.limit", request.RequestLimit),
                new Param("request.locationId", request.RequestLocationId),
                new Param("request.offset", request.RequestOffset),
                new Param("request.sessionTypeId", request.RequestSessionTypeId),
                new Param("request.staffIds", request.RequestStaffIds),
                new Param("request.startDateTime", request.RequestStartDateTime?.ToIso8601()),
            ],
            [new HeaderParam("siteId", request.SiteId), new HeaderParam("authorization", request.Authorization)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetStaffResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieves the available image URLs for a specified staff member, including desktop and mobile versions.
    /// &lt;br /&gt;
    /// The resolution of these images is determined by the Mindbody product at the time the image is uploaded. Staff images are automatically resized within Core (typically around 200×151 pixels), and this endpoint surfaces only the stored versions. The API does not resize or limit the images itself .
    /// &lt;br /&gt;
    /// For more information about how image sizes are managed in Mindbody product, refer to the related support article: <see href="https://support.mindbodyonline.com/s/article/203253783-Staff-profiles-Creating-logins-updating-info-and-enabling-settings?language=en_US">link here</see>.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetStaffImageUrlResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<GetStaffImageUrlResponse> GetStaffImageUrl(GetStaffImageUrlOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/staff/imageurl"),
            [new TemplateParam("version", request.Version)],
            [new Param("request.staffId", request.RequestStaffId)],
            [new HeaderParam("siteId", request.SiteId), new HeaderParam("authorization", request.Authorization)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetStaffImageUrlResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get configured staff permissions for a staff member.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetStaffPermissionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<GetStaffPermissionsResponse> GetStaffPermissions(GetStaffPermissionsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/staff/staffpermissions"),
            [new TemplateParam("version", request.Version)],
            [new Param("request.staffId", request.RequestStaffId)],
            [new HeaderParam("siteId", request.SiteId), new HeaderParam("authorization", request.Authorization)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetStaffPermissionsResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Gets a list of active session types for a specific staff member. A staff user token must be included with staff assigned the ManageStaffPayRates permission.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetStaffSessionTypesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<GetStaffSessionTypesResponse> GetStaffSessionTypes(GetStaffSessionTypesOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/staff/sessiontypes"),
            [new TemplateParam("version", request.Version)],
            [
                new Param("request.staffId", request.RequestStaffId),
                new Param("request.limit", request.RequestLimit),
                new Param("request.offset", request.RequestOffset),
                new Param("request.onlineOnly", request.RequestOnlineOnly),
                new Param("request.programIds", request.RequestProgramIds),
            ],
            [new HeaderParam("siteId", request.SiteId), new HeaderParam("authorization", request.Authorization)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetStaffSessionTypesResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Updates an existing staff member record at the specified business. The ID is a required parameters for this request.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateStaffResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<UpdateStaffResponse> UpdateStaff(UpdateStaffOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/staff/updatestaff"),
            [new TemplateParam("version", request.Version)],
            [],
            [
                new HeaderParam("siteId", request.SiteId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateStaffResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Assigns a permission group to a staff member. A staff user token must be included with staff assigned the ManageStaffPayRates permission.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateStaffPermissionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<UpdateStaffPermissionsResponse> UpdateStaffPermissions(UpdateStaffPermissionsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/staff/updatestaffpermissions"),
            [new TemplateParam("version", request.Version)],
            [],
            [
                new HeaderParam("siteId", request.SiteId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateStaffPermissionsResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);
}
