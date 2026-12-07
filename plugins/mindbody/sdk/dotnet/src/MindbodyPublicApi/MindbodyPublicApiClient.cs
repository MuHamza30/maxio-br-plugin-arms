using System.Net.Http;
using MindbodyPublicApi.Api;
using MindbodyPublicApi.Core;
using MindbodyPublicApi.Core.Configuration;
using MindbodyPublicApi.Core.Logging;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi;

public sealed class MindbodyPublicApiClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public MindbodyPublicApiClient(HttpClient httpClient, MindbodyPublicApiClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "MindbodyPublicApiClient/v6 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "v6"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("MINDBODY_PUBLIC_API_LOG"),
            "MindbodyPublicApiClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public AppointmentApi AppointmentApi => field ??= new AppointmentApi(_rawClient, _server, _auth);

    public ClassApi ClassApi => field ??= new ClassApi(_rawClient, _server, _auth);

    public ClientApi ClientApi => field ??= new ClientApi(_rawClient, _server, _auth);

    public CrossSite CrossSite => field ??= new CrossSite(_rawClient, _server, _auth);

    public Enrollment Enrollment => field ??= new Enrollment(_rawClient, _server, _auth);

    public Payroll Payroll => field ??= new Payroll(_rawClient, _server, _auth);

    public PickASpot PickASpot => field ??= new PickASpot(_rawClient, _server, _auth);

    public PricingOption PricingOption => field ??= new PricingOption(_rawClient, _server, _auth);

    public SaleApi SaleApi => field ??= new SaleApi(_rawClient, _server, _auth);

    public SiteApi SiteApi => field ??= new SiteApi(_rawClient, _server, _auth);

    public StaffApi StaffApi => field ??= new StaffApi(_rawClient, _server, _auth);

    public UserToken UserToken => field ??= new UserToken(_rawClient, _server, _auth);
}
