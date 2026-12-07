using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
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
using MindbodyPublicApi.Requests.ClassApi;

namespace MindbodyPublicApi.Api;

public sealed class ClassApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ClassApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// This endpoint adds a class schedule. For a single day schedule, the EndDate parameter can be omitted.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="WrittenClassSchedulesInfo"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<WrittenClassSchedulesInfo> AddClassSchedule(AddClassScheduleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/class/addclassschedule"),
            [new TemplateParam("version", request.Version)],
            [],
            [
                new HeaderParam("siteId", request.SiteId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<WrittenClassSchedulesInfo>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// This endpoint adds a client to a class or to a class waiting list. To prevent overbooking a class or booking outside the schedule windows set forth by the business, it is necessary to first check the capacity level of the class (‘MaxCapacity’ and 'TotalBooked’) and the 'IsAvailable’ parameter by running the GetClasses REQUEST. It is helpful to use this endpoint in the following situations:
    /// * Use after calling <c>GET Clients</c> and <c>GET Classes</c> so that you are sure which client to book in which class.
    /// * If adding a client to a class from a waiting list, use this call after you call <c>GET WaitlistEntries</c> and determine the ID of the waiting list from which you are moving the client.
    /// * If adding a client to a class and using a pricing option that the client has already purchased, use this call after you call <c>GET ClientServices</c> to determine the ID of the pricing option that the client wants to use.
    ///
    /// If you add a client to a class and the client purchases a new pricing option, use <c>GET Services</c>, <c>GET Classes</c>, and then <c>POST CheckoutShoppingCart</c> in place of this call.
    ///
    /// This endpoint also supports cross-regional class bookings. If you want to perform a cross-regional class booking, set <c>CrossRegionalBooking</c> to <c>true</c>. This endpoint does not support adding a user to a waiting list using a cross-regional client pricing option(service). Cross-regional booking workflows do not support client service scheduling restrictions.
    ///
    /// When performing a cross-regional class booking, this endpoint loops through the first ten sites that the client is associated with, looks for client pricing options at each of those sites, and then uses the oldest client pricing option found.It is important to note that this endpoint only loops through a maximum of ten associated client sites. If a <c>ClientID</c> is associated with more than ten sites in an organization, this endpoint only loops through the first ten.If you know that a client has a client service at another site, you can specify that site using the <c>CrossRegionalBookingClientServiceSiteId</c> query parameter.
    ///
    /// If you perform a cross-regional booking, two additional fields are included in the <c>SessionType</c> object of the response:
    /// * <c>SiteID</c>, which specifies where the client service is coming from
    /// * <c>CrossRegionalBookingPerformed</c>, a Boolean field that is set to <c>true</c>
    ///
    /// As a prerequisite to using this endpoint, your <c>SourceName</c> must have been granted access to the organization to which the site belongs.
    ///
    /// Note: Request deduplication is enabled for this endpoint. More information can be found in the <see href="https://developers.mindbodyonline.com/ui/documentation/public-api#/net-standard-library/mindbody-public-api-v6-0/request-deduplication">Request Deduplication Page</see>.
    /// Use the <c>X-RequestDeduplication-Skip</c> header to bypass deduplication if necessary. This may be useful in scenarios where you want to ensure a new appointment is created regardless of previous identical requests.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AddClientToClassResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<AddClientToClassResponse> AddClientToClass(AddClientToClassOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/class/addclienttoclass"),
            [new TemplateParam("version", request.Version)],
            [],
            [
                new HeaderParam("siteId", request.SiteId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AddClientToClassResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// This endpoint will cancel a single class from studio.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CancelSingleClassResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<CancelSingleClassResponse> CancelSingleClass(CancelSingleClassOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/class/cancelsingleclass"),
            [new TemplateParam("version", request.Version)],
            [],
            [
                new HeaderParam("siteId", request.SiteId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CancelSingleClassResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// To find class descriptions associated with <b>scheduled classes</b>, pass <c>StaffId</c>, <c>StartClassDateTime</c>, <c>EndClassDateTime</c>, or <c>LocationId</c> in the request.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetClassDescriptionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<GetClassDescriptionsResponse> GetClassDescriptions(GetClassDescriptionsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/class/classdescriptions"),
            [new TemplateParam("version", request.Version)],
            [
                new Param("request.classDescriptionId", request.RequestClassDescriptionId),
                new Param("request.endClassDateTime", request.RequestEndClassDateTime?.ToIso8601()),
                new Param("request.includeInactive", request.RequestIncludeInactive),
                new Param("request.limit", request.RequestLimit),
                new Param("request.locationId", request.RequestLocationId),
                new Param("request.offset", request.RequestOffset),
                new Param("request.programIds", request.RequestProgramIds),
                new Param("request.staffId", request.RequestStaffId),
                new Param("request.startClassDateTime", request.RequestStartClassDateTime?.ToIso8601()),
            ],
            [new HeaderParam("siteId", request.SiteId), new HeaderParam("authorization", request.Authorization)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetClassDescriptionsResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get class schedules.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetClassSchedulesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<GetClassSchedulesResponse> GetClassSchedules(GetClassSchedulesOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/class/classschedules"),
            [new TemplateParam("version", request.Version)],
            [
                new Param("request.classScheduleIds", request.RequestClassScheduleIds),
                new Param("request.endDate", request.RequestEndDate?.ToIso8601()),
                new Param("request.limit", request.RequestLimit),
                new Param("request.locationIds", request.RequestLocationIds),
                new Param("request.offset", request.RequestOffset),
                new Param("request.programIds", request.RequestProgramIds),
                new Param("request.sessionTypeIds", request.RequestSessionTypeIds),
                new Param("request.staffIds", request.RequestStaffIds),
                new Param("request.startDate", request.RequestStartDate?.ToIso8601()),
            ],
            [new HeaderParam("siteId", request.SiteId), new HeaderParam("authorization", request.Authorization)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetClassSchedulesResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Returns a list of visits that contain information for a specified class. On success, this request returns the class object in the response with a list of visits.
    /// If an invalid date is provided through the attribute LastModifiedDate the attribute will default to null
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetClassVisitsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<GetClassVisitsResponse> GetClassVisits(GetClassVisitsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/class/classvisits"),
            [new TemplateParam("version", request.Version)],
            [
                new Param("request.classID", request.RequestClassId),
                new Param("request.lastModifiedDate", request.RequestLastModifiedDate?.ToIso8601()),
                new Param("request.useSiteSettingsStaffName", request.RequestUseSiteSettingsStaffName),
            ],
            [new HeaderParam("siteId", request.SiteId), new HeaderParam("authorization", request.Authorization)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetClassVisitsResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get scheduled classes.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetClassesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<GetClassesResponse> GetClasses(GetClassesOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/class/classes"),
            [new TemplateParam("version", request.Version)],
            [
                new Param("request.classDescriptionIds", request.RequestClassDescriptionIds),
                new Param("request.classIds", request.RequestClassIds),
                new Param("request.classScheduleIds", request.RequestClassScheduleIds),
                new Param("request.clientId", request.RequestClientId),
                new Param("request.endDateTime", request.RequestEndDateTime?.ToIso8601()),
                new Param("request.hideCanceledClasses", request.RequestHideCanceledClasses),
                new Param("request.lastModifiedDate", request.RequestLastModifiedDate?.ToIso8601()),
                new Param("request.limit", request.RequestLimit),
                new Param("request.locationIds", request.RequestLocationIds),
                new Param("request.offset", request.RequestOffset),
                new Param("request.programIds", request.RequestProgramIds),
                new Param("request.schedulingWindow", request.RequestSchedulingWindow),
                new Param("request.semesterIds", request.RequestSemesterIds),
                new Param("request.sessionTypeIds", request.RequestSessionTypeIds),
                new Param("request.staffIds", request.RequestStaffIds),
                new Param("request.startDateTime", request.RequestStartDateTime?.ToIso8601()),
                new Param("request.uniqueClientId", request.RequestUniqueClientId),
            ],
            [new HeaderParam("siteId", request.SiteId), new HeaderParam("authorization", request.Authorization)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetClassesResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// This endpoint will provide all the data related to courses depending on the access level.&lt;br /&gt;
    /// Note: The Authorization is an optional header.If Authorization header is not passed, the response will be masked else full response will be provided.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetCoursesReponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<GetCoursesReponse> GetCourses(GetCoursesOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/class/courses"),
            [new TemplateParam("version", request.Version)],
            [
                new Param("getCoursesRequest.courseIDs", request.GetCoursesRequestCourseIDs),
                new Param("getCoursesRequest.endDate", request.GetCoursesRequestEndDate?.ToIso8601()),
                new Param("getCoursesRequest.limit", request.GetCoursesRequestLimit),
                new Param("getCoursesRequest.locationIDs", request.GetCoursesRequestLocationIDs),
                new Param("getCoursesRequest.offset", request.GetCoursesRequestOffset),
                new Param("getCoursesRequest.programIDs", request.GetCoursesRequestProgramIDs),
                new Param("getCoursesRequest.semesterIDs", request.GetCoursesRequestSemesterIDs),
                new Param("getCoursesRequest.staffIDs", request.GetCoursesRequestStaffIDs),
                new Param("getCoursesRequest.startDate", request.GetCoursesRequestStartDate?.ToIso8601()),
            ],
            [new HeaderParam("siteId", request.SiteId), new HeaderParam("authorization", request.Authorization)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetCoursesReponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// This endpoint retrieves the business class semesters.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetSemestersResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<GetSemestersResponse> GetSemesters(GetSemestersOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/class/semesters"),
            [new TemplateParam("version", request.Version)],
            [
                new Param("request.active", request.RequestActive),
                new Param("request.endDate", request.RequestEndDate?.ToIso8601()),
                new Param("request.limit", request.RequestLimit),
                new Param("request.offset", request.RequestOffset),
                new Param("request.semesterIDs", request.RequestSemesterIDs),
                new Param("request.startDate", request.RequestStartDate?.ToIso8601()),
            ],
            [new HeaderParam("siteId", request.SiteId), new HeaderParam("authorization", request.Authorization)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetSemestersResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Returns a list of waiting list entries for a specified class schedule or class. The request requires staff credentials and either a class schedule ID or class ID.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetWaitlistEntriesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<GetWaitlistEntriesResponse> GetWaitlistEntries(GetWaitlistEntriesOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/class/waitlistentries"),
            [new TemplateParam("version", request.Version)],
            [
                new Param("request.classIds", request.RequestClassIds),
                new Param("request.classScheduleIds", request.RequestClassScheduleIds),
                new Param("request.clientIds", request.RequestClientIds),
                new Param("request.hidePastEntries", request.RequestHidePastEntries),
                new Param("request.limit", request.RequestLimit),
                new Param("request.offset", request.RequestOffset),
                new Param("request.waitlistEntryIds", request.RequestWaitlistEntryIds),
            ],
            [new HeaderParam("siteId", request.SiteId), new HeaderParam("authorization", request.Authorization)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetWaitlistEntriesResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Remove a client from a class.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RemoveClientFromClassResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<RemoveClientFromClassResponse> RemoveClientFromClass(RemoveClientFromClassOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/class/removeclientfromclass"),
            [new TemplateParam("version", request.Version)],
            [],
            [
                new HeaderParam("siteId", request.SiteId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RemoveClientFromClassResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// This endpoint can be utilized for removing multiple clients from multiple classes in one request.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RemoveClientsFromClassesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<RemoveClientsFromClassesResponse> RemoveClientsFromClasses(RemoveClientsFromClassesOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/class/removeclientsfromclasses"),
            [new TemplateParam("version", request.Version)],
            [],
            [
                new HeaderParam("siteId", request.SiteId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RemoveClientsFromClassesResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// This endpoint does not return a response. If a call to this endpoint results in a 200 OK HTTP status code, then the call was successful.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> RemoveFromWaitlist2(RemoveFromWaitlist2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/class/removefromwaitlist"),
            [new TemplateParam("version", request.Version)],
            [new Param("request.waitlistEntryIds", request.RequestWaitlistEntryIds)],
            [
                new HeaderParam("siteId", request.SiteId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Substitute a class teacher.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SubstituteClassTeacherResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<SubstituteClassTeacherResponse> SubstituteClassTeacher(SubstituteClassTeacherOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/class/substituteclassteacher"),
            [new TemplateParam("version", request.Version)],
            [],
            [
                new HeaderParam("siteId", request.SiteId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SubstituteClassTeacherResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// This endpoint updates one or more editable properties of a class identified by the provided ClassId.
    /// Supported properties include class-level attributes such as the theme name and other configurable values
    /// supplied in the request payload.
    ///
    /// It is recommended to use this endpoint in the following scenarios:
    /// * When an existing class needs to be updated without creating a new class.
    /// * When modifying class metadata that affects how the class is displayed or categorized.
    ///
    /// The request must include a valid ClassId. If the ClassId is missing or less than or equal to zero,
    /// the request is rejected with a validation error.
    ///
    /// The request body is mapped into an internal update model and processed by the class engine. Only the properties
    /// provided in the request are updated. All other class attributes remain unchanged, subject to business rules
    /// and validation constraints.
    ///
    /// A successful request returns HTTP 202 Accepted, indicating that the update request has been accepted
    /// for processing. No response body is returned.
    ///
    /// As a prerequisite to calling this endpoint, the caller’s SourceName must be authorized to update class
    /// data for the site associated with the specified class.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task UpdateClass(UpdateClassOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/class/updateclass"),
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
    /// This endpoint updates a class schedule.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="WrittenClassSchedulesInfo"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<WrittenClassSchedulesInfo> UpdateClassSchedule(UpdateClassScheduleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/class/updateclassschedule"),
            [new TemplateParam("version", request.Version)],
            [],
            [
                new HeaderParam("siteId", request.SiteId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<WrittenClassSchedulesInfo>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// This endpoint updates the notes of class instances based on the schedule's schedule ID.
    /// Note: Every coming class instance for the given ScheduleID will have the notes updated the same way.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task UpdateClassScheduleNotes(UpdateClassScheduleNotesOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/class/updateclassschedulenotes/{classScheduleId}"),
            [
                new TemplateParam("version", request.Version),
                new TemplateParam("classScheduleId", request.ClassScheduleId),
            ],
            [],
            [
                new HeaderParam("siteId", request.SiteId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            VoidResponse.Instance,
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);
}
