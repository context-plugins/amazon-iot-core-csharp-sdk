using System.Net.Http;
using AmazonIotCore.Api;
using AmazonIotCore.Core;
using AmazonIotCore.Core.Configuration;
using AmazonIotCore.Core.Logging;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore;

/// <summary>
/// Generated from AWS's published Smithy model for AWS IoT. 1 operation(s).
/// </summary>
public sealed class AmazonIotCoreClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonIotCoreClient(HttpClient httpClient, AmazonIotCoreClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonIotCoreClient/2015-05-28 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2015-05-28"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_IOT_CORE_LOG"),
            "AmazonIotCoreClient",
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

    public AcceptCertificateTransfer AcceptCertificateTransfer =>
        field ??= new AcceptCertificateTransfer(_rawClient, _server, _auth);

    public ActiveViolations ActiveViolations => field ??= new ActiveViolations(_rawClient, _server, _auth);

    public AttachedPolicies AttachedPolicies => field ??= new AttachedPolicies(_rawClient, _server, _auth);

    public Audit Audit => field ??= new Audit(_rawClient, _server, _auth);

    public Authorizer Authorizer => field ??= new Authorizer(_rawClient, _server, _auth);

    public Authorizers Authorizers => field ??= new Authorizers(_rawClient, _server, _auth);

    public BehaviorModelTraining BehaviorModelTraining =>
        field ??= new BehaviorModelTraining(_rawClient, _server, _auth);

    public BillingGroups BillingGroups => field ??= new BillingGroups(_rawClient, _server, _auth);

    public CacertificateApi CacertificateApi => field ??= new CacertificateApi(_rawClient, _server, _auth);

    public Cacertificates Cacertificates => field ??= new Cacertificates(_rawClient, _server, _auth);

    public CancelCertificateTransfer CancelCertificateTransfer =>
        field ??= new CancelCertificateTransfer(_rawClient, _server, _auth);

    public CertificateApi CertificateApi => field ??= new CertificateApi(_rawClient, _server, _auth);

    public CertificateProviders CertificateProviders => field ??= new CertificateProviders(_rawClient, _server, _auth);

    public Certificates Certificates => field ??= new Certificates(_rawClient, _server, _auth);

    public CertificatesByCa CertificatesByCa => field ??= new CertificatesByCa(_rawClient, _server, _auth);

    public CertificatesOutGoing CertificatesOutGoing => field ??= new CertificatesOutGoing(_rawClient, _server, _auth);

    public CommandExecutions CommandExecutions => field ??= new CommandExecutions(_rawClient, _server, _auth);

    public Commands Commands => field ??= new Commands(_rawClient, _server, _auth);

    public Confirmdestination Confirmdestination => field ??= new Confirmdestination(_rawClient, _server, _auth);

    public CustomMetric CustomMetric => field ??= new CustomMetric(_rawClient, _server, _auth);

    public CustomMetrics CustomMetrics => field ??= new CustomMetrics(_rawClient, _server, _auth);

    public Data Data => field ??= new Data(_rawClient, _server, _auth);

    public DefaultAuthorizer DefaultAuthorizer => field ??= new DefaultAuthorizer(_rawClient, _server, _auth);

    public Destinations Destinations => field ??= new Destinations(_rawClient, _server, _auth);

    public Detect Detect => field ??= new Detect(_rawClient, _server, _auth);

    public DeviceProfiles DeviceProfiles => field ??= new DeviceProfiles(_rawClient, _server, _auth);

    public Dimensions Dimensions => field ??= new Dimensions(_rawClient, _server, _auth);

    public DomainConfigurations DomainConfigurations => field ??= new DomainConfigurations(_rawClient, _server, _auth);

    public DynamicThingGroups DynamicThingGroups => field ??= new DynamicThingGroups(_rawClient, _server, _auth);

    public EffectivePolicies EffectivePolicies => field ??= new EffectivePolicies(_rawClient, _server, _auth);

    public Endpoint Endpoint => field ??= new Endpoint(_rawClient, _server, _auth);

    public EventConfigurations EventConfigurations => field ??= new EventConfigurations(_rawClient, _server, _auth);

    public FleetMetric FleetMetric => field ??= new FleetMetric(_rawClient, _server, _auth);

    public FleetMetrics FleetMetrics => field ??= new FleetMetrics(_rawClient, _server, _auth);

    public FuotaTasks FuotaTasks => field ??= new FuotaTasks(_rawClient, _server, _auth);

    public Indexing Indexing => field ??= new Indexing(_rawClient, _server, _auth);

    public Indices Indices => field ??= new Indices(_rawClient, _server, _auth);

    public JobTemplates JobTemplates => field ??= new JobTemplates(_rawClient, _server, _auth);

    public Jobs Jobs => field ??= new Jobs(_rawClient, _server, _auth);

    public KeysAndCertificate KeysAndCertificate => field ??= new KeysAndCertificate(_rawClient, _server, _auth);

    public LogLevels LogLevels => field ??= new LogLevels(_rawClient, _server, _auth);

    public LoggingOptionsApi LoggingOptionsApi => field ??= new LoggingOptionsApi(_rawClient, _server, _auth);

    public ManagedJobTemplates ManagedJobTemplates => field ??= new ManagedJobTemplates(_rawClient, _server, _auth);

    public MetricValues MetricValues => field ??= new MetricValues(_rawClient, _server, _auth);

    public Mitigationactions Mitigationactions => field ??= new Mitigationactions(_rawClient, _server, _auth);

    public MulticastGroups MulticastGroups => field ??= new MulticastGroups(_rawClient, _server, _auth);

    public NetworkAnalyzerConfigurationsApi NetworkAnalyzerConfigurationsApi =>
        field ??= new NetworkAnalyzerConfigurationsApi(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public OtaUpdates OtaUpdates => field ??= new OtaUpdates(_rawClient, _server, _auth);

    public Packages Packages => field ??= new Packages(_rawClient, _server, _auth);

    public PartnerAccounts PartnerAccounts => field ??= new PartnerAccounts(_rawClient, _server, _auth);

    public Policies Policies => field ??= new Policies(_rawClient, _server, _auth);

    public PolicyPrincipals PolicyPrincipals => field ??= new PolicyPrincipals(_rawClient, _server, _auth);

    public PolicyTargets PolicyTargets => field ??= new PolicyTargets(_rawClient, _server, _auth);

    public PositionConfigurations PositionConfigurations =>
        field ??= new PositionConfigurations(_rawClient, _server, _auth);

    public PrincipalPolicies PrincipalPolicies => field ??= new PrincipalPolicies(_rawClient, _server, _auth);

    public Principals Principals => field ??= new Principals(_rawClient, _server, _auth);

    public ProvisioningTemplates ProvisioningTemplates =>
        field ??= new ProvisioningTemplates(_rawClient, _server, _auth);

    public Registrationcode Registrationcode => field ??= new Registrationcode(_rawClient, _server, _auth);

    public RejectCertificateTransfer RejectCertificateTransfer =>
        field ??= new RejectCertificateTransfer(_rawClient, _server, _auth);

    public RoleAliases RoleAliases => field ??= new RoleAliases(_rawClient, _server, _auth);

    public Rules Rules => field ??= new Rules(_rawClient, _server, _auth);

    public SecurityProfileBehaviors SecurityProfileBehaviors =>
        field ??= new SecurityProfileBehaviors(_rawClient, _server, _auth);

    public SecurityProfiles SecurityProfiles => field ??= new SecurityProfiles(_rawClient, _server, _auth);

    public SecurityProfilesForTarget SecurityProfilesForTarget =>
        field ??= new SecurityProfilesForTarget(_rawClient, _server, _auth);

    public ServiceProfiles ServiceProfiles => field ??= new ServiceProfiles(_rawClient, _server, _auth);

    public Session Session => field ??= new Session(_rawClient, _server, _auth);

    public Shadows Shadows => field ??= new Shadows(_rawClient, _server, _auth);

    public Streams Streams => field ??= new Streams(_rawClient, _server, _auth);

    public Suitedefinitions Suitedefinitions => field ??= new Suitedefinitions(_rawClient, _server, _auth);

    public Suiteruns Suiteruns => field ??= new Suiteruns(_rawClient, _server, _auth);

    public Tags Tags => field ??= new Tags(_rawClient, _server, _auth);

    public TargetPolicies TargetPolicies => field ??= new TargetPolicies(_rawClient, _server, _auth);

    public Tasks Tasks => field ??= new Tasks(_rawClient, _server, _auth);

    public TestAuthorization TestAuthorization => field ??= new TestAuthorization(_rawClient, _server, _auth);

    public ThingGroups ThingGroups => field ??= new ThingGroups(_rawClient, _server, _auth);

    public ThingRegistrationTasks ThingRegistrationTasks =>
        field ??= new ThingRegistrationTasks(_rawClient, _server, _auth);

    public ThingTypes ThingTypes => field ??= new ThingTypes(_rawClient, _server, _auth);

    public Things Things => field ??= new Things(_rawClient, _server, _auth);

    public TransferCertificate TransferCertificate => field ??= new TransferCertificate(_rawClient, _server, _auth);

    public Untag Untag => field ??= new Untag(_rawClient, _server, _auth);

    public V2LoggingLevel V2LoggingLevel => field ??= new V2LoggingLevel(_rawClient, _server, _auth);

    public V2LoggingOptions V2LoggingOptions => field ??= new V2LoggingOptions(_rawClient, _server, _auth);

    public Versions Versions => field ??= new Versions(_rawClient, _server, _auth);

    public ViolationEvents ViolationEvents => field ??= new ViolationEvents(_rawClient, _server, _auth);

    public Violations Violations => field ??= new Violations(_rawClient, _server, _auth);

    public WirelessDeviceImportTaskApi WirelessDeviceImportTaskApi =>
        field ??= new WirelessDeviceImportTaskApi(_rawClient, _server, _auth);

    public WirelessDevices WirelessDevices => field ??= new WirelessDevices(_rawClient, _server, _auth);

    public WirelessGatewayTaskDefinitions WirelessGatewayTaskDefinitions =>
        field ??= new WirelessGatewayTaskDefinitions(_rawClient, _server, _auth);

    public WirelessGateways WirelessGateways => field ??= new WirelessGateways(_rawClient, _server, _auth);
}
