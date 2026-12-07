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
using MindbodyPublicApi.Requests.ClientApi;

namespace MindbodyPublicApi.Api;

public sealed class ClientApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ClientApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Records that the client accepted the business's current liability waiver, the same release that <c>UpdateClient</c> makes with <c>LiabilityRelease</c> set to <c>true</c>.
    /// This endpoint requires staff user credentials.
    ///
    /// * The agreement date is set by the server to the current business time. <c>ReleasedBy</c> is <c>0</c> for owner and admin credentials and the staff ID for staff credentials.
    /// * Only the client at the current business is released, the request is never propagated cross-regionally. The client's other profile fields, including <c>Active</c>, are not changed.
    /// * When the client already accepted the current waiver text (<c>LiabilityRelease</c> is <c>true</c> and the agreement date is not older than the waiver's last modification), nothing is changed and the current release is returned. The request is safe to retry.
    /// * A client who never accepted, whose acceptance expired, or who accepted an older text is released again.
    ///
    /// Errors:
    /// * <c>400 WaiverDisabled</c>: the business does not require a liability waiver or the waiver has no text.
    /// * <c>400 MissingRequiredFields</c>: <c>ClientId</c> is missing.
    /// * <c>404 ClientNotFound</c>: no client with this ID at the business.
    /// * <c>409 WaiverVersionOutdated</c>: the waiver changed after <c>WaiverVersionDateTime</c>. <c>Error.ModifiedDateTime</c> carries the current waiver's modification date in UTC. Get the current waiver with <c>GET site/liabilitywaiver</c> and ask the client to accept it again.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AcceptLiabilityWaiverResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<AcceptLiabilityWaiverResponse> AcceptLiabilityWaiver(AcceptLiabilityWaiverOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/client/acceptliabilitywaiver"),
            [new TemplateParam("version", request.Version)],
            [],
            [
                new HeaderParam("siteId", request.SiteId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AcceptLiabilityWaiverResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Marks a client as arrived for a specified location. A staff user token must be included with staff assigned the LaunchSignInScreen permission.
    ///
    /// When used on a site that is part of a region, the following additional logic will apply:
    ///
    /// * When a client exists within the region but not at the studio where the arrival is being logged, a local client record will be automatically created.
    /// * If the local client does not have an applicable local membership or pricing option, a membership or pricing option will be automatically used if it exists elsewhere within the region.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AddArrivalResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<AddArrivalResponse> AddArrival(AddArrivalOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/client/addarrival"),
            [new TemplateParam("version", request.Version)],
            [],
            [
                new HeaderParam("siteId", request.SiteId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AddArrivalResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Starting the week of May 11th, 2020 all versions of the Public API will no longer allow duplicate clients to be created. This applies to both adding a client and updating a client record. A duplicate client is created when two profiles have the same first name, last name and email.&lt;br /&gt;
    /// Creates a new client record at the specified business. Passing a User Token as Authorization will create a client and respect Business Mode required fields. Omitting the token will create a client and respect Consumer Mode required fields. To make sure you are collecting all required pieces of information, first run GetRequired ClientFields.&lt;br /&gt;
    /// If you have purchased an Ultimate tier then this endpoint will automatically start showing new opportunity on Sales Pipeline.
    /// &lt;br /&gt;
    /// The response status can be "Success" or "PartialSuccess". When "PartialSuccess" is returned, only retry the failed non-critical operations, not the client creation itself.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AddClientResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<AddClientResponse> AddClient(AddClientOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/client/addclient"),
            [new TemplateParam("version", request.Version)],
            [],
            [
                new HeaderParam("siteId", request.SiteId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AddClientResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// This endpoint adds direct debit info to a client’s account. This endpoint requires staff user credentials.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AddClientDirectDebitInfoResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<AddClientDirectDebitInfoResponse> AddClientDirectDebitInfo(AddClientDirectDebitInfoOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/client/addclientdirectdebitinfo"),
            [new TemplateParam("version", request.Version)],
            [],
            [
                new HeaderParam("siteId", request.SiteId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AddClientDirectDebitInfoResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Add a contact log to a client's account.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ContactLog"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<ContactLog> AddContactLog(AddContactLogOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/client/addcontactlog"),
            [new TemplateParam("version", request.Version)],
            [],
            [
                new HeaderParam("siteId", request.SiteId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ContactLog>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// This endpoint adds a formula note for a specified client or specified client appointment. A staff user token must be included with staff assigned permission to view client profile or have both ViewAppointmentDetails and ModifyAppointment permissions.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FormulaNoteResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<FormulaNoteResponse> AddFormulaNote(AddFormulaNoteOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/client/addclientformulanote"),
            [new TemplateParam("version", request.Version)],
            [],
            [
                new HeaderParam("siteId", request.SiteId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FormulaNoteResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// This endpoint deletes an existing formula note. A staff user token must be included with staff assigned permission to view client profile or have both ViewAppointmentDetails and ModifyAppointment permissions.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task DeleteClientFormulaNote(DeleteClientFormulaNoteOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/client/clientformulanote"),
            [new TemplateParam("version", request.Version)],
            [
                new Param("request.clientId", request.RequestClientId),
                new Param("request.formulaNoteId", request.RequestFormulaNoteId),
                new Param("request.limit", request.RequestLimit),
                new Param("request.offset", request.RequestOffset),
            ],
            [
                new HeaderParam("siteId", request.SiteId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// This endpoint deletes contactlog of client. This endpoint requires staff user credentials.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteContactLog(DeleteContactLogOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/client/deletecontactlog"),
            [new TemplateParam("version", request.Version)],
            [
                new Param("request.clientId", request.RequestClientId),
                new Param("request.contactLogId", request.RequestContactLogId),
                new Param("request.test", request.RequestTest),
            ],
            [
                new HeaderParam("siteId", request.SiteId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// This endpoint deletes direct debit info from a client’s account. This endpoint requires staff user credentials.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteDirectDebitInfo(DeleteDirectDebitInfoRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/client/clientdirectdebitinfo"),
            [new TemplateParam("version", request.Version)],
            [new Param("clientId", request.ClientId)],
            [
                new HeaderParam("siteId", request.SiteId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Please note that client memberships with location restrictions can only be used to pay for scheduled services at the site to which they belong. Memberships with location restrictions can not be used to pay for scheduled services at other sites within an organization.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetActiveClientMembershipsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<GetActiveClientMembershipsResponse> GetActiveClientMemberships(GetActiveClientMembershipsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/client/activeclientmemberships"),
            [new TemplateParam("version", request.Version)],
            [
                new Param("request.clientId", request.RequestClientId),
                new Param("request.clientAssociatedSitesOffset", request.RequestClientAssociatedSitesOffset),
                new Param("request.crossRegionalLookup", request.RequestCrossRegionalLookup),
                new Param("request.limit", request.RequestLimit),
                new Param("request.locationId", request.RequestLocationId),
                new Param("request.offset", request.RequestOffset),
                new Param("request.uniqueClientId", request.RequestUniqueClientId),
            ],
            [new HeaderParam("siteId", request.SiteId), new HeaderParam("authorization", request.Authorization)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetActiveClientMembershipsResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// The endpoint returns a list of memberships for multiple clients we pass in query parameter. Please note that clients memberships with location restrictions can only be used to pay for scheduled services at the site to which they belong. Memberships with location restrictions can not be used to pay for scheduled services at other sites within an organization.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetActiveClientsMembershipsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<GetActiveClientsMembershipsResponse> GetActiveClientsMemberships(GetActiveClientsMembershipsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/client/activeclientsmemberships"),
            [new TemplateParam("version", request.Version)],
            [
                new Param("request.clientIds", request.RequestClientIds),
                new Param("request.clientAssociatedSitesOffset", request.RequestClientAssociatedSitesOffset),
                new Param("request.crossRegionalLookup", request.RequestCrossRegionalLookup),
                new Param("request.limit", request.RequestLimit),
                new Param("request.locationId", request.RequestLocationId),
                new Param("request.offset", request.RequestOffset),
            ],
            [new HeaderParam("siteId", request.SiteId), new HeaderParam("authorization", request.Authorization)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetActiveClientsMembershipsResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get account balance information for one or more client(s).
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetClientAccountBalancesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<GetClientAccountBalancesResponse> GetClientAccountBalances(GetClientAccountBalancesOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/client/clientaccountbalances"),
            [new TemplateParam("version", request.Version)],
            [
                new Param("request.clientIds", request.RequestClientIds),
                new Param("request.balanceDate", request.RequestBalanceDate?.ToIso8601()),
                new Param("request.classId", request.RequestClassId),
                new Param("request.limit", request.RequestLimit),
                new Param("request.offset", request.RequestOffset),
            ],
            [new HeaderParam("siteId", request.SiteId), new HeaderParam("authorization", request.Authorization)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetClientAccountBalancesResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// This endpoint returns complete client information along with list of purchased services, contract details, membership details and arrival programs for a specific client.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetClientCompleteInfoResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<GetClientCompleteInfoResponse> GetClientCompleteInfo(GetClientCompleteInfoOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/client/clientcompleteinfo"),
            [new TemplateParam("version", request.Version)],
            [
                new Param("request.clientId", request.RequestClientId),
                new Param("request.clientAssociatedSitesOffset", request.RequestClientAssociatedSitesOffset),
                new Param("request.crossRegionalLookup", request.RequestCrossRegionalLookup),
                new Param("request.endDate", request.RequestEndDate?.ToIso8601()),
                new Param("request.excludeInactiveSites", request.RequestExcludeInactiveSites),
                new Param("request.requiredClientData", request.RequestRequiredClientData),
                new Param("request.showActiveOnly", request.RequestShowActiveOnly),
                new Param("request.startDate", request.RequestStartDate?.ToIso8601()),
                new Param("request.uniqueClientId", request.RequestUniqueClientId),
                new Param("request.useActivateDate", request.RequestUseActivateDate),
            ],
            [
                new HeaderParam("siteId", request.SiteId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("consumer-identity-token", request.ConsumerIdentityToken),
            ],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetClientCompleteInfoResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get contracts that a client has purchased.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetClientContractsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<GetClientContractsResponse> GetClientContracts(GetClientContractsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/client/clientcontracts"),
            [new TemplateParam("version", request.Version)],
            [
                new Param("request.clientId", request.RequestClientId),
                new Param("request.clientAssociatedSitesOffset", request.RequestClientAssociatedSitesOffset),
                new Param("request.crossRegionalLookup", request.RequestCrossRegionalLookup),
                new Param("request.limit", request.RequestLimit),
                new Param("request.offset", request.RequestOffset),
                new Param("request.uniqueClientId", request.RequestUniqueClientId),
            ],
            [new HeaderParam("siteId", request.SiteId), new HeaderParam("authorization", request.Authorization)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetClientContractsResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// This endpoint gets client records that would be considered duplicates based on case-insensitive matching of the client's first name, last name, and email. For there to be results, all three parameters must match a client record. This endpoint requires staff user credentials.
    ///
    /// An empty <c>ClientDuplicates</c> object in the response from this endpoint indicates that there were no client records found that match the first name, last name, and email fields passed in.
    ///
    /// If one client record is returned, it is not a duplicate itself, but no other client record can be created or updated that would match this client's first name, last name, and email combination.
    ///
    /// If more than one client record is returned, these clients are duplicates of each other.We recommend discussing with the business how they would like to resolve duplicate records in the event the response contains more than one client record.Businesses can use the Merge Duplicate Clients tool in the Core Business Mode software to resolve the duplicate client records.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetClientDuplicatesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<GetClientDuplicatesResponse> GetClientDuplicates(GetClientDuplicatesOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/client/clientduplicates"),
            [new TemplateParam("version", request.Version)],
            [
                new Param("request.email", request.RequestEmail),
                new Param("request.firstName", request.RequestFirstName),
                new Param("request.lastName", request.RequestLastName),
                new Param("request.limit", request.RequestLimit),
                new Param("request.offset", request.RequestOffset),
            ],
            [new HeaderParam("siteId", request.SiteId), new HeaderParam("authorization", request.Authorization)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetClientDuplicatesResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// <b>*QueryParams</b>*: Enables to retrieve cross regional formula notes for a client, or for a specific appointment. The two parameters are optional, however at least one must be provided. This endpoint supports pagination.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetClientFormulaNotesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<GetClientFormulaNotesResponse> GetClientFormulaNotes(GetClientFormulaNotesOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/client/clientformulanotes"),
            [new TemplateParam("version", request.Version)],
            [
                new Param("request.appointmentId", request.RequestAppointmentId),
                new Param("request.clientId", request.RequestClientId),
                new Param("request.limit", request.RequestLimit),
                new Param("request.offset", request.RequestOffset),
            ],
            [new HeaderParam("siteId", request.SiteId), new HeaderParam("authorization", request.Authorization)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetClientFormulaNotesResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Client indexes are used to analyze client demographics. A business owner can set up different categories with sets of values which they can assign to each client. Client indexes are used in client searches, for tagging clients so that the owner can send mass emails to similar groups, and for many reports.
    ///
    /// For more information, see Client Indexes and <see href="https://support.mindbodyonline.com/s/article/203261653-Client-indexes-and-client-index-values-video-tutorial?language=en_USclient">Client Index Values (video tutorial)</see>.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetClientIndexesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<GetClientIndexesResponse> GetClientIndexes(GetClientIndexesOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/client/clientindexes"),
            [new TemplateParam("version", request.Version)],
            [new Param("request.requiredOnly", request.RequestRequiredOnly)],
            [new HeaderParam("siteId", request.SiteId), new HeaderParam("authorization", request.Authorization)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetClientIndexesResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Gets a list of purchases made by a specific client.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetClientPurchasesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<GetClientPurchasesResponse> GetClientPurchases(GetClientPurchasesOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/client/clientpurchases"),
            [new TemplateParam("version", request.Version)],
            [
                new Param("request.clientId", request.RequestClientId),
                new Param("request.endDate", request.RequestEndDate?.ToIso8601()),
                new Param("request.limit", request.RequestLimit),
                new Param("request.offset", request.RequestOffset),
                new Param("request.saleId", request.RequestSaleId),
                new Param("request.startDate", request.RequestStartDate?.ToIso8601()),
                new Param("request.uniqueClientId", request.RequestUniqueClientId),
            ],
            [new HeaderParam("siteId", request.SiteId), new HeaderParam("authorization", request.Authorization)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetClientPurchasesResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Gets a list of referral types. Referral types are options that new clients can choose to identify how they learned about the business. Referral types are typically used for the sign-up process.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetClientReferralTypesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<GetClientReferralTypesResponse> GetClientReferralTypes(GetClientReferralTypesOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/client/clientreferraltypes"),
            [new TemplateParam("version", request.Version)],
            [new Param("request.includeInactive", request.RequestIncludeInactive)],
            [new HeaderParam("siteId", request.SiteId), new HeaderParam("authorization", request.Authorization)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetClientReferralTypesResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Gets the client rewards.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetClientRewardsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<GetClientRewardsResponse> GetClientRewards(GetClientRewardsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/client/clientrewards"),
            [new TemplateParam("version", request.Version)],
            [
                new Param("request.clientId", request.RequestClientId),
                new Param("request.endDate", request.RequestEndDate?.ToIso8601()),
                new Param("request.limit", request.RequestLimit),
                new Param("request.offset", request.RequestOffset),
                new Param("request.startDate", request.RequestStartDate?.ToIso8601()),
            ],
            [new HeaderParam("siteId", request.SiteId), new HeaderParam("authorization", request.Authorization)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetClientRewardsResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// This endpoint can be utilized to retrieve scheduled visits which is associated with the requested client.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetClientScheduleResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<GetClientScheduleResponse> GetClientSchedule(GetClientScheduleOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/client/clientschedule"),
            [new TemplateParam("version", request.Version)],
            [
                new Param("request.clientAssociatedSitesOffset", request.RequestClientAssociatedSitesOffset),
                new Param("request.clientId", request.RequestClientId),
                new Param("request.crossRegionalLookup", request.RequestCrossRegionalLookup),
                new Param("request.endDate", request.RequestEndDate?.ToIso8601()),
                new Param("request.includeWaitlistEntries", request.RequestIncludeWaitlistEntries),
                new Param("request.limit", request.RequestLimit),
                new Param("request.offset", request.RequestOffset),
                new Param("request.startDate", request.RequestStartDate?.ToIso8601()),
                new Param("request.uniqueClientId", request.RequestUniqueClientId),
            ],
            [new HeaderParam("siteId", request.SiteId), new HeaderParam("authorization", request.Authorization)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetClientScheduleResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get pricing options that a client has purchased.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetClientServicesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<GetClientServicesResponse> GetClientServices(GetClientServicesOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/client/clientservices"),
            [new TemplateParam("version", request.Version)],
            [
                new Param("request.classId", request.RequestClassId),
                new Param("request.classScheduleID", request.RequestClassScheduleId),
                new Param("request.clientAssociatedSitesOffset", request.RequestClientAssociatedSitesOffset),
                new Param("request.clientId", request.RequestClientId),
                new Param("request.clientIds", request.RequestClientIds),
                new Param("request.crossRegionalLookup", request.RequestCrossRegionalLookup),
                new Param("request.endDate", request.RequestEndDate?.ToIso8601()),
                new Param("request.excludeInactiveSites", request.RequestExcludeInactiveSites),
                new Param("request.ignoreCrossRegionalSiteLimit", request.RequestIgnoreCrossRegionalSiteLimit),
                new Param("request.limit", request.RequestLimit),
                new Param("request.locationIds", request.RequestLocationIds),
                new Param("request.offset", request.RequestOffset),
                new Param("request.programIds", request.RequestProgramIds),
                new Param("request.sessionTypeId", request.RequestSessionTypeId),
                new Param("request.showActiveOnly", request.RequestShowActiveOnly),
                new Param("request.startDate", request.RequestStartDate?.ToIso8601()),
                new Param("request.uniqueClientId", request.RequestUniqueClientId),
                new Param("request.uniqueClientIds", request.RequestUniqueClientIds),
                new Param("request.useActivateDate", request.RequestUseActivateDate),
                new Param("request.visitCount", request.RequestVisitCount),
            ],
            [new HeaderParam("siteId", request.SiteId), new HeaderParam("authorization", request.Authorization)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetClientServicesResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Gets the Client Visits for a specific client.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetClientVisitsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<GetClientVisitsResponse> GetClientVisits(GetClientVisitsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/client/clientvisits"),
            [new TemplateParam("version", request.Version)],
            [
                new Param("request.clientAssociatedSitesOffset", request.RequestClientAssociatedSitesOffset),
                new Param("request.clientId", request.RequestClientId),
                new Param("request.crossRegionalLookup", request.RequestCrossRegionalLookup),
                new Param("request.endDate", request.RequestEndDate?.ToIso8601()),
                new Param("request.excludeTypeTakenDescriptions", request.RequestExcludeTypeTakenDescriptions),
                new Param("request.limit", request.RequestLimit),
                new Param("request.offset", request.RequestOffset),
                new Param("request.order", request.RequestOrder),
                new Param("request.startDate", request.RequestStartDate?.ToIso8601()),
                new Param("request.uniqueClientId", request.RequestUniqueClientId),
                new Param("request.unpaidsOnly", request.RequestUnpaidsOnly),
            ],
            [new HeaderParam("siteId", request.SiteId), new HeaderParam("authorization", request.Authorization)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetClientVisitsResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// This endpoint requires staff user credentials. This endpoint supports pagination. See Pagination for a description of the Pagination information.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetClientsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<GetClientsResponse> GetClients(GetClientsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/client/clients"),
            [new TemplateParam("version", request.Version)],
            [
                new Param("request.clientIDs", request.RequestClientIDs),
                new Param("request.includeInactive", request.RequestIncludeInactive),
                new Param("request.isProspect", request.RequestIsProspect),
                new Param("request.lastModifiedDate", request.RequestLastModifiedDate?.ToIso8601()),
                new Param("request.limit", request.RequestLimit),
                new Param("request.offset", request.RequestOffset),
                new Param("request.searchText", request.RequestSearchText),
                new Param("request.uniqueIds", request.RequestUniqueIds),
            ],
            [new HeaderParam("siteId", request.SiteId), new HeaderParam("authorization", request.Authorization)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetClientsResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// This endpoint contains a variety of filters that can return not just all contact logs, but also system-generated contact logs, contact logs assigned to specific staff members, and contact logs of specific types or subtypes.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetContactLogTypesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<GetContactLogTypesResponse> GetContactLogTypes(GetContactLogTypesOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/client/contactlogtypes"),
            [new TemplateParam("version", request.Version)],
            [
                new Param("request.contactLogTypeId", request.RequestContactLogTypeId),
                new Param("request.limit", request.RequestLimit),
                new Param("request.offset", request.RequestOffset),
            ],
            [new HeaderParam("siteId", request.SiteId), new HeaderParam("authorization", request.Authorization)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetContactLogTypesResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// This endpoint contains a variety of filters that can return not just all contact logs, but also system-generated contact logs, contact logs assigned to specific staff members, and contact logs of specific types or subtypes.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetContactLogsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<GetContactLogsResponse> GetContactLogs(GetContactLogsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/client/contactlogs"),
            [new TemplateParam("version", request.Version)],
            [
                new Param("request.clientId", request.RequestClientId),
                new Param("request.endDate", request.RequestEndDate?.ToIso8601()),
                new Param("request.limit", request.RequestLimit),
                new Param("request.offset", request.RequestOffset),
                new Param("request.showSystemGenerated", request.RequestShowSystemGenerated),
                new Param("request.staffIds", request.RequestStaffIds),
                new Param("request.startDate", request.RequestStartDate?.ToIso8601()),
                new Param("request.subtypeIds", request.RequestSubtypeIds),
                new Param("request.typeIds", request.RequestTypeIds),
            ],
            [new HeaderParam("siteId", request.SiteId), new HeaderParam("authorization", request.Authorization)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetContactLogsResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Returns a list of sites that a particular client ID (also referred to as an RSSID) or a client email address is associated with in a cross-regional organization. Either the <c>ClientID</c> or <c>Email</c> parameter is required. If both are provided, the <c>ClientID</c> is used.
    ///
    /// Use this endpoint to retrieve information for other Public API endpoints, about the same client at multiple sites within an organization. To use this endpoint, your developer account must have been granted permission to the site's entire organization.
    ///
    /// Note that this endpoint does not work on the Developer Sandbox site, as it is not set up for cross-regional use cases.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetCrossRegionalClientAssociationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<GetCrossRegionalClientAssociationsResponse> GetCrossRegionalClientAssociations(GetCrossRegionalClientAssociationsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/client/crossregionalclientassociations"),
            [new TemplateParam("version", request.Version)],
            [
                new Param("request.clientId", request.RequestClientId),
                new Param("request.email", request.RequestEmail),
                new Param("request.excludeInactiveSites", request.RequestExcludeInactiveSites),
                new Param("request.firstName", request.RequestFirstName),
                new Param("request.lastName", request.RequestLastName),
                new Param("request.limit", request.RequestLimit),
                new Param("request.offset", request.RequestOffset),
                new Param("request.uniqueClientId", request.RequestUniqueClientId),
                new Param("request.v2", request.RequestV2),
            ],
            [new HeaderParam("siteId", request.SiteId), new HeaderParam("authorization", request.Authorization)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetCrossRegionalClientAssociationsResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a site's configured custom client fields.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetCustomClientFieldsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<GetCustomClientFieldsResponse> GetCustomClientFields(GetCustomClientFieldsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/client/customclientfields"),
            [new TemplateParam("version", request.Version)],
            [new Param("request.limit", request.RequestLimit), new Param("request.offset", request.RequestOffset)],
            [new HeaderParam("siteId", request.SiteId), new HeaderParam("authorization", request.Authorization)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetCustomClientFieldsResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// This endpoint returns direct debit info stored on a client's account. This endpoint requires staff user credentials.
    ///
    /// A null response from this endpoint indicates that the client has no usable direct debit information on their account.Use the POST AddClientDirectDebitInfo endpoint to add direct debit information to a client’s account.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DirectDebitInfo"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<DirectDebitInfo> GetDirectDebitInfo(GetDirectDebitInfoRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/client/clientdirectdebitinfo"),
            [new TemplateParam("version", request.Version)],
            [new Param("clientId", request.ClientId)],
            [new HeaderParam("siteId", request.SiteId), new HeaderParam("authorization", request.Authorization)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DirectDebitInfo>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Gets the list of fields that a new client has to fill out in business mode, specifically for the sign-up process. <c>AddClient</c> and <c>UpdateClient</c> validate against these fields.
    ///
    /// This endpoint has no query parameters.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetRequiredClientFieldsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<GetRequiredClientFieldsResponse> GetRequiredClientFields(GetRequiredClientFieldsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/client/requiredclientfields"),
            [new TemplateParam("version", request.Version)],
            [],
            [new HeaderParam("siteId", request.SiteId), new HeaderParam("authorization", request.Authorization)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetRequiredClientFieldsResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// This endpoint helps to merge clients.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> MergeClient(MergeClientRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/client/mergeclients"),
            [new TemplateParam("version", request.Version)],
            [],
            [
                new HeaderParam("siteId", request.SiteId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// This endpoint requires staff user credentials.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> SendAutoEmail(SendAutoEmailOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/client/sendautoemail"),
            [new TemplateParam("version", request.Version)],
            [],
            [
                new HeaderParam("siteId", request.SiteId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Send a password reset email to a client.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> SendPasswordResetEmail(SendPasswordResetEmailOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/client/sendpasswordresetemail"),
            [new TemplateParam("version", request.Version)],
            [],
            [
                new HeaderParam("siteId", request.SiteId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Suspend client contract
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SuspendContractResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<SuspendContractResponse> SuspendContract(SuspendContractOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/client/suspendcontract"),
            [new TemplateParam("version", request.Version)],
            [],
            [
                new HeaderParam("siteId", request.SiteId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SuspendContractResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// This endpoint terminates a client contract. This endpoint requires staff user credentials with TerminateClientContract permission.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TerminateContractResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<TerminateContractResponse> TerminateContract(TerminateContractOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/client/terminatecontract"),
            [new TemplateParam("version", request.Version)],
            [],
            [
                new HeaderParam("siteId", request.SiteId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<TerminateContractResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Starting the week of May 11th, 2020 all versions of the Public API will no longer allow duplicate clients to be created. This applies to both adding a client and updating a client record. A duplicate client is created when two profiles have the same first name, last name and email.&lt;br /&gt;
    /// Updates an existing client for a specific subscriber.Passing a User Token as Authorization respects Business Mode required fields.Omitting the token respects Consumer Mode required fields.To make sure you are collecting all required pieces of information, first run GetRequiredClientFields.
    /// &lt;br /&gt;.
    /// Use this endpoint as follows:
    /// * If you need to update the <c>ReferredBy</c> parameter, use this endpoint after calling <c>GET ClientReferralTypes</c>.
    /// * When updating a client's home location, use after calling <c>GET Locations</c>.
    /// * If you are updating a client's stored credit card, use after calling <c>GET AcceptedCardTypes</c> so that you can make sure the card is a type that is accepted at the subscriber.
    /// * If this endpoint is used on a cross-regional site, passing in a client's RSSID and email address creates a cross-regional link. This means that the client is created in cross-regional sites where the client does not exist and <c>GET CrossRegionalClientAssociations</c> returns all appropriate cross-regional sites.
    /// * When <c>CrossRegionalUpdate</c> is omitted or set to <c>true</c>, the client's updated information is propagated to all of the region's sites. If <c>CrossRegionalUpdate</c> is set to <c>false</c>, only the local client is updated.
    /// * Important: Starting in June 2025, the fields RSSID, Prefix, Name, Email, Birthday, Phone, and Address will automatically update cross-regionally when changed, regardless of the CrossRegionalUpdate setting. The update is rolling out on a per customer basis and is expected to complete to all customers by September 2025.
    ///
    /// Note that the following items cannot be updated for a cross-regional client:
    /// * <c>ClientCreditCard</c>.<c>CardId</c>
    /// * <c>ClientIndexes</c>
    /// * <c>ClientRelationships</c>
    /// * <c>CustomClientFields</c>
    /// * <c>SalesReps</c>
    /// * <c>SendAccountEmails</c>
    /// * <c>SendAccountTexts</c>
    /// * <c>SendPromotionalEmails</c>
    /// * <c>SendPromotionalTexts</c>
    /// * <c>SendScheduleEmails</c>
    /// * <c>SendScheduleTexts</c>
    /// * <c>Gender</c> (for site custom values)
    ///
    /// Custom client Gender options can only be created with non-cross-regional requests.
    ///
    /// ### Updating a stored credit card with <c>CardId</c>
    ///
    /// <c>ClientCreditCard</c> accepts an optional <c>CardId</c>: the ID of a card already held in Mindbody's payment vault, as returned when that card was collected. Supplying it makes that card the client's card on file without sending the card number again. Card metafields (expiration, last four, card type) are resolved from the identified card when it is stored — not from the card that was previously on file.
    ///
    /// This is only available when the feature has been enabled for your business or integration. If it has not been, a request containing <c>CardId</c> is rejected; it is never treated as a raw-card update and the <c>CardId</c> is never ignored.
    ///
    /// When using <c>CardId</c>:
    /// * <c>CrossRegionalUpdate</c> must be set to <c>false</c>. <c>CardId</c> updates the local site only, so it is listed alongside the other fields that cannot be updated across a region: a cross-regional request that supplies it is rejected with <c>ValidationFailed</c> and asks you to make the update at each individual site. Note that <c>CrossRegionalUpdate</c> defaults to <c>true</c> when omitted, so it must be sent explicitly.
    /// * The following fields describe the card itself and must be omitted, because the card is already stored. Sending any of them alongside <c>CardId</c> returns an error naming the fields that conflicted, and nothing is written:
    ///   * <c>CardHolder</c>
    ///   * <c>CardNumber</c>
    ///   * <c>ExpMonth</c>
    ///   * <c>ExpYear</c>
    ///   * <c>LastFour</c>
    ///   * <c>PostalCode</c>
    ///   * <c>CardType</c>
    /// * <c>Address</c>, <c>City</c> and <c>State</c> may be supplied and are applied to the stored card. Any billing detail you do not supply keeps the value it already had.
    /// * If the client has no card on file, the request adds one rather than returning an error.
    /// * A <c>CardId</c> request never deletes the card on file. Omitting <c>CardNumber</c> deletes the stored card only on the existing raw-card flow; when <c>CardId</c> is present it is read as a request to attach the identified card.
    /// * <c>CardId</c> is request-only and is never returned on the response. The response <c>ClientCreditCard</c> describes the card on file (masked number, last four, expiry, brand, billing address) without echoing the vault id.
    ///
    /// Requests that do not contain a <c>CardId</c> are unaffected by all of the above and behave exactly as they did before.
    ///
    /// If you have purchased an Ultimate tier then this endpoint will automatically start showing a new opportunity on Sales Pipeline.It will create a new opportunity if the current request modify the contact as follows::
    ///
    /// * You need to update the <c>IsProspect</c> parameter, to <c>true</c>.
    /// * You need to update the <c>ProspectStage</c>.<c>Description parameter</c>, to <c>New Lead</c>.&lt;br /&gt;
    ///
    /// Updates made to any inactive clients will automatically reactivate the client unless the <c>Acive</c> property is explicitly set to <c>false</c> in the request body.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateClientResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<UpdateClientResponse> UpdateClient(UpdateClientOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/client/updateclient"),
            [new TemplateParam("version", request.Version)],
            [],
            [
                new HeaderParam("siteId", request.SiteId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateClientResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// This endpoint can be used to update the amount and/or the item of a client’s autopay schedule.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Contract"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<Contract> UpdateClientContractAutopays(UpdateClientContractAutopaysOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/client/updateclientcontractautopays"),
            [new TemplateParam("version", request.Version)],
            [],
            [
                new HeaderParam("siteId", request.SiteId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Contract>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Earns or redeems rewards points for a given client, based on site settings. Cross regional rewards are not supported at this time.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetClientRewardsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<GetClientRewardsResponse> UpdateClientRewards(UpdateClientRewardsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/client/clientrewards"),
            [new TemplateParam("version", request.Version)],
            [],
            [
                new HeaderParam("siteId", request.SiteId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetClientRewardsResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Updates the active date and/or expiration date of a client pricing option. This request requires staff user credentials. If the active date is modified, the expiration date is also modified accordingly. If the expiration date is modified, the active date is unchanged.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateClientServiceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<UpdateClientServiceResponse> UpdateClientService(UpdateClientServiceOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/client/updateclientservice"),
            [new TemplateParam("version", request.Version)],
            [],
            [
                new HeaderParam("siteId", request.SiteId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateClientServiceResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Updates the status of the specified visit.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateClientVisitResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<UpdateClientVisitResponse> UpdateClientVisit(UpdateClientVisitOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/client/updateclientvisit"),
            [new TemplateParam("version", request.Version)],
            [],
            [
                new HeaderParam("siteId", request.SiteId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateClientVisitResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update a contact log on a client's account.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ContactLog"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<ContactLog> UpdateContactLog(UpdateContactLogOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/client/updatecontactlog"),
            [new TemplateParam("version", request.Version)],
            [],
            [
                new HeaderParam("siteId", request.SiteId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ContactLog>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Uploads a document file for a specific client. Returns a string representation of the image byte array. The maximum size file that can be uploaded is <b>4MB</b>.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UploadClientDocumentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<UploadClientDocumentResponse> UploadClientDocument(UploadClientDocumentOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/client/uploadclientdocument"),
            [new TemplateParam("version", request.Version)],
            [],
            [
                new HeaderParam("siteId", request.SiteId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UploadClientDocumentResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Uploads a client’s profile photo. The maximum file size is 4 MB and acceptable file types are:
    /// * bmp
    /// * jpeg
    /// * gif
    /// * tiff
    /// * png
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UploadClientPhotoResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<UploadClientPhotoResponse> UploadClientPhoto(UploadClientPhotoOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/public/v{version}/client/uploadclientphoto"),
            [new TemplateParam("version", request.Version)],
            [],
            [
                new HeaderParam("siteId", request.SiteId),
                new HeaderParam("authorization", request.Authorization),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UploadClientPhotoResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);
}
