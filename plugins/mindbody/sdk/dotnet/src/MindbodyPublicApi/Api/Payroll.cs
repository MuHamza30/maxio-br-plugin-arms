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
using MindbodyPublicApi.Requests.Payroll;

namespace MindbodyPublicApi.Api;

public sealed class Payroll
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Payroll(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// A staff authorization token is not required for this endpoint, but if one is passed, its permissions are honored. Depending on the access permissions configured for the staff member whose token is passed,
    /// the endpoint returns either only the payroll information for that staff member or it returns the payroll information for all staff members.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetCommissionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<GetCommissionsResponse> GetCommissions(GetCommissionsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/payroll/commissions"),
            [new TemplateParam("version", request.Version)],
            [
                new Param("request.endDateTime", request.RequestEndDateTime?.ToIso8601()),
                new Param("request.limit", request.RequestLimit),
                new Param("request.locationId", request.RequestLocationId),
                new Param("request.offset", request.RequestOffset),
                new Param("request.staffId", request.RequestStaffId),
                new Param("request.startDateTime", request.RequestStartDateTime?.ToIso8601()),
            ],
            [new HeaderParam("siteId", request.SiteId), new HeaderParam("authorization", request.Authorization)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetCommissionsResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// A staff authorization token is not required for this endpoint, but if one is passed, its permissions are honored. Depending on the access permissions configured for the staff member whose token is passed, the endpoint returns either only the payroll information for that staff member or it returns the payroll information for all staff members.
    ///
    /// Note that if a staff member is not paid for a class, earnings of zero are returned by this endpoint.
    ///
    /// Note that this endpoint calculates both bonus and no-reg rates for assistants.These rates are not supported by the Payroll report in the web interface.
    ///
    /// Note that this endpoint returns both the teacher’s adjusted rate and the assistant’s pay rate when the assistant is paid by the teacher.The Payroll report in the web interface only returns the teacher’s adjusted rate.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetScheduledServiceEarningsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<GetScheduledServiceEarningsResponse> GetScheduledServiceEarnings(GetScheduledServiceEarningsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/payroll/scheduledserviceearnings"),
            [new TemplateParam("version", request.Version)],
            [
                new Param("request.endDateTime", request.RequestEndDateTime?.ToIso8601()),
                new Param("request.limit", request.RequestLimit),
                new Param("request.locationId", request.RequestLocationId),
                new Param("request.offset", request.RequestOffset),
                new Param("request.scheduledServiceId", request.RequestScheduledServiceId),
                new Param("request.scheduledServiceType", request.RequestScheduledServiceType),
                new Param("request.staffId", request.RequestStaffId),
                new Param("request.startDateTime", request.RequestStartDateTime?.ToIso8601()),
            ],
            [new HeaderParam("siteId", request.SiteId), new HeaderParam("authorization", request.Authorization)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetScheduledServiceEarningsResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// This endpoint returns information for all locations. The <b>View reports for all locations permission </b>is not supported for staff auth tokens.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetTimeCardsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<GetTimeCardsResponse> GetTimeCards(GetTimeCardsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/payroll/timecards"),
            [new TemplateParam("version", request.Version)],
            [
                new Param("request.endDateTime", request.RequestEndDateTime?.ToIso8601()),
                new Param("request.limit", request.RequestLimit),
                new Param("request.locationId", request.RequestLocationId),
                new Param("request.offset", request.RequestOffset),
                new Param("request.staffId", request.RequestStaffId),
                new Param("request.startDateTime", request.RequestStartDateTime?.ToIso8601()),
            ],
            [new HeaderParam("siteId", request.SiteId), new HeaderParam("authorization", request.Authorization)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetTimeCardsResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// A staff authorization token is not required for this endpoint, but if one is passed, its permissions are honored. Depending on the access permissions configured for the staff member whose token is passed,
    /// the endpoint returns either only the payroll information for that staff member or it returns the payroll information for all staff members.
    /// This endpoint returns information for all locations.The<b> View reports for all locations </b>permission is not supported for staff auth tokens.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetTipsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<GetTipsResponse> GetTips(GetTipsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/payroll/tips"),
            [new TemplateParam("version", request.Version)],
            [
                new Param("request.endDateTime", request.RequestEndDateTime?.ToIso8601()),
                new Param("request.limit", request.RequestLimit),
                new Param("request.locationId", request.RequestLocationId),
                new Param("request.offset", request.RequestOffset),
                new Param("request.staffId", request.RequestStaffId),
                new Param("request.startDateTime", request.RequestStartDateTime?.ToIso8601()),
            ],
            [new HeaderParam("siteId", request.SiteId), new HeaderParam("authorization", request.Authorization)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetTipsResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);
}
