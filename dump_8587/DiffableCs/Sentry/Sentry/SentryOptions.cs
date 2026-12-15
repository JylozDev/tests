namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
public class SentryOptions
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Type", "Lazy"})]
		public static Func<ValueTuple`2<Type, Lazy`1<ISentryEventProcessor>>, ISentryEventProcessor> <>9__388_9; //Field offset: 0x8
		[Nullable(0)]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Type", "Lazy"})]
		public static Func<ValueTuple`2<Type, Lazy`1<ISentryEventExceptionProcessor>>, ISentryEventExceptionProcessor> <>9__388_12; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public static Func<IList`1<StringOrRegex>> <>9__388_13; //Field offset: 0x18
		[Nullable(0)]
		public static Func<Func`1<IEnumerable`1<ISentryEventProcessor>>, IEnumerable`1<ISentryEventProcessor>> <>9__411_0; //Field offset: 0x20
		[Nullable(0)]
		public static Func<Func`1<IEnumerable`1<ISentryTransactionProcessor>>, IEnumerable`1<ISentryTransactionProcessor>> <>9__412_0; //Field offset: 0x28
		[Nullable(0)]
		public static Func<Func`1<IEnumerable`1<ISentryEventExceptionProcessor>>, IEnumerable`1<ISentryEventExceptionProcessor>> <>9__413_0; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal ISentryEventExceptionProcessor <.ctor>b__388_12(ValueTuple<Type, Lazy`1<ISentryEventExceptionProcessor>> x) { }

		internal IList<StringOrRegex> <.ctor>b__388_13() { }

		[NullableContext(0)]
		internal ISentryEventProcessor <.ctor>b__388_9(ValueTuple<Type, Lazy`1<ISentryEventProcessor>> x) { }

		[NullableContext(0)]
		internal IEnumerable<ISentryEventProcessor> <GetAllEventProcessors>b__411_0(Func<IEnumerable`1<ISentryEventProcessor>> p) { }

		[NullableContext(0)]
		internal IEnumerable<ISentryEventExceptionProcessor> <GetAllExceptionProcessors>b__413_0(Func<IEnumerable`1<ISentryEventExceptionProcessor>> p) { }

		[NullableContext(0)]
		internal IEnumerable<ISentryTransactionProcessor> <GetAllTransactionProcessors>b__412_0(Func<IEnumerable`1<ISentryTransactionProcessor>> p) { }

	}

	[CompilerGenerated]
	private sealed class <>c__390
	{
		[Nullable(0)]
		public static readonly <>c__390<TIntegration> <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Predicate<ISdkIntegration> <>9__390_0; //Field offset: 0x0

		private static <>c__390`1() { }

		public <>c__390`1() { }

		internal bool <RemoveIntegration>b__390_0(ISdkIntegration integration) { }

	}

	[CompilerGenerated]
	private sealed class <>c__392
	{
		[Nullable(0)]
		public static readonly <>c__392<TFilter> <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Predicate<IExceptionFilter> <>9__392_0; //Field offset: 0x0

		private static <>c__392`1() { }

		public <>c__392`1() { }

		internal bool <RemoveExceptionFilter>b__392_0(IExceptionFilter filter) { }

	}

	[CompilerGenerated]
	private sealed class <>c__404
	{
		[Nullable(0)]
		public static readonly <>c__404<TProcessor> <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1, 1, 1})]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Type", "Lazy"})]
		public static Predicate<ValueTuple`2<Type, Lazy`1<ISentryEventProcessor>>> <>9__404_0; //Field offset: 0x0

		private static <>c__404`1() { }

		public <>c__404`1() { }

		internal bool <RemoveEventProcessor>b__404_0(ValueTuple<Type, Lazy`1<ISentryEventProcessor>> processor) { }

	}

	[CompilerGenerated]
	private sealed class <>c__408
	{
		[Nullable(0)]
		public static readonly <>c__408<TProcessor> <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Predicate<ISentryTransactionProcessor> <>9__408_0; //Field offset: 0x0

		private static <>c__408`1() { }

		public <>c__408`1() { }

		internal bool <RemoveTransactionProcessor>b__408_0(ISentryTransactionProcessor processor) { }

	}

	[CompilerGenerated]
	private sealed class <>c__420
	{
		[Nullable(0)]
		public static readonly <>c__420<TIntegration> <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<ISdkIntegration, Boolean> <>9__420_0; //Field offset: 0x0

		private static <>c__420`1() { }

		public <>c__420`1() { }

		[NullableContext(0)]
		internal bool <HasIntegration>b__420_0(ISdkIntegration integration) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass148_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		public Func<SentryEvent, SentryEvent> beforeSend; //Field offset: 0x10

		public <>c__DisplayClass148_0() { }

		internal SentryEvent <SetBeforeSend>b__0(SentryEvent event, SentryHint _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass153_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		public Func<SentryTransaction, SentryTransaction> beforeSendTransaction; //Field offset: 0x10

		public <>c__DisplayClass153_0() { }

		internal SentryTransaction <SetBeforeSendTransaction>b__0(SentryTransaction transaction, SentryHint _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass158_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		public Func<Breadcrumb, Breadcrumb> beforeBreadcrumb; //Field offset: 0x10

		public <>c__DisplayClass158_0() { }

		internal Breadcrumb <SetBeforeBreadcrumb>b__0(Breadcrumb breadcrumb, SentryHint _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass32_0
	{
		[Nullable(0)]
		public IClientReportRecorder value; //Field offset: 0x10

		public <>c__DisplayClass32_0() { }

		internal IClientReportRecorder <set_ClientReportRecorder>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass36_0
	{
		[Nullable(0)]
		public ISentryStackTraceFactory value; //Field offset: 0x10

		public <>c__DisplayClass36_0() { }

		internal ISentryStackTraceFactory <set_SentryStackTraceFactory>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass400_0
	{
		[Nullable(0)]
		public ISentryEventExceptionProcessor processor; //Field offset: 0x10

		public <>c__DisplayClass400_0() { }

		internal ISentryEventExceptionProcessor <AddExceptionProcessor>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass402_0
	{
		[Nullable(0)]
		public ISentryEventProcessor processor; //Field offset: 0x10

		public <>c__DisplayClass402_0() { }

		internal ISentryEventProcessor <AddEventProcessor>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass415_0
	{
		[Nullable(0)]
		public IHasTags hasTags; //Field offset: 0x10
		[Nullable(0)]
		public Func<KeyValuePair`2<String, String>, Boolean> <>9__0; //Field offset: 0x18

		public <>c__DisplayClass415_0() { }

		[NullableContext(0)]
		internal bool <ApplyDefaultTags>b__0(KeyValuePair<String, String> t) { }

	}

	[CompilerGenerated]
	private sealed class <get_Integrations>d__66 : IEnumerable<ISdkIntegration>, IEnumerable, IEnumerator<ISdkIntegration>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private ISdkIntegration <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		[Nullable(0)]
		public SentryOptions <>4__this; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Enumerator<ISdkIntegration> <>7__wrap1; //Field offset: 0x30

		private override ISdkIntegration System.Collections.Generic.IEnumerator<Sentry.Integrations.ISdkIntegration>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <get_Integrations>d__66(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<ISdkIntegration> System.Collections.Generic.IEnumerable<Sentry.Integrations.ISdkIntegration>.GetEnumerator() { }

		[DebuggerHidden]
		private override ISdkIntegration System.Collections.Generic.IEnumerator<Sentry.Integrations.ISdkIntegration>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[Flags]
	[NullableContext(0)]
	public enum DefaultIntegrations : int
	{
		AutoSessionTrackingIntegration = 1,
		AppDomainUnhandledExceptionIntegration = 2,
		AppDomainProcessExitIntegration = 4,
		UnobservedTaskExceptionIntegration = 8,
		GlobalRootScopeIntegration = 256,
	}

	private const RegexOptions DefaultRegexOptions = 520; //Field offset: 0x0
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private Dictionary<String, String> _defaultTags; //Field offset: 0x10
	[CompilerGenerated]
	[Nullable(2)]
	private IScopeStackContainer <ScopeStackContainer>k__BackingField; //Field offset: 0x18
	[Nullable(new IL2CPP_TYPE_U1[] {1, 2})]
	private readonly Lazy<String> _lazyInstallationId; //Field offset: 0x20
	private Nullable<Boolean> _isGlobalModeEnabled; //Field offset: 0x28
	[CompilerGenerated]
	[Nullable(2)]
	private IScopeObserver <ScopeObserver>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private bool <EnableScopeSync>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private bool <EnableBackpressureHandling>k__BackingField; //Field offset: 0x39
	[CompilerGenerated]
	[Nullable(2)]
	private ITransport <Transport>k__BackingField; //Field offset: 0x40
	private Lazy<IClientReportRecorder> _clientReportRecorder; //Field offset: 0x48
	private Lazy<ISentryStackTraceFactory> _sentryStackTraceFactory; //Field offset: 0x50
	[CompilerGenerated]
	private readonly int <SentryVersion>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1, 1})]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Type", "Lazy"})]
	private List<ValueTuple`2<Type, Lazy`1<ISentryEventExceptionProcessor>>> <ExceptionProcessors>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private List<ISentryTransactionProcessor> <TransactionProcessors>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1, 1})]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Type", "Lazy"})]
	private List<ValueTuple`2<Type, Lazy`1<ISentryEventProcessor>>> <EventProcessors>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private List<Func`1<IEnumerable`1<ISentryEventProcessor>>> <EventProcessorsProviders>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private List<Func`1<IEnumerable`1<ISentryTransactionProcessor>>> <TransactionProcessorsProviders>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private List<Func`1<IEnumerable`1<ISentryEventExceptionProcessor>>> <ExceptionProcessorsProviders>k__BackingField; //Field offset: 0x88
	private DefaultIntegrations _defaultIntegrations; //Field offset: 0x90
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private List<IExceptionFilter> <ExceptionFilters>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private IList<StringOrRegex> <TagFilters>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[Nullable(2)]
	private IBackgroundWorker <BackgroundWorker>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[Nullable(2)]
	private ISentryHttpClientFactory <SentryHttpClientFactory>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private ISentryScopeStateProcessor <SentryScopeStateProcessor>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private List<StringOrRegex> <InAppExclude>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private List<StringOrRegex> <InAppInclude>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private bool <SendDefaultPii>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private bool <IsEnvironmentUser>k__BackingField; //Field offset: 0xD1
	[CompilerGenerated]
	[Nullable(2)]
	private string <ServerName>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private bool <AttachStacktrace>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private int <MaxBreadcrumbs>k__BackingField; //Field offset: 0xE4
	private Nullable<Single> _sampleRate; //Field offset: 0xE8
	[CompilerGenerated]
	[Nullable(2)]
	private string <Release>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	[Nullable(2)]
	private string <Distribution>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	[Nullable(2)]
	private string <Environment>k__BackingField; //Field offset: 0x100
	[Nullable(2)]
	private string _dsn; //Field offset: 0x108
	[Nullable(2)]
	internal Dsn _parsedDsn; //Field offset: 0x110
	private readonly Lazy<String> _sentryBaseUrl; //Field offset: 0x118
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1, 2})]
	private Func<SentryEvent, SentryHint, SentryEvent> _beforeSend; //Field offset: 0x120
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1, 2})]
	private Func<SentryTransaction, SentryHint, SentryTransaction> _beforeSendTransaction; //Field offset: 0x128
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1, 2})]
	private Func<Breadcrumb, SentryHint, Breadcrumb> _beforeBreadcrumb; //Field offset: 0x130
	[CompilerGenerated]
	private bool <EnableLogs>k__BackingField; //Field offset: 0x138
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 2})]
	private Func<SentryLog, SentryLog> _beforeSendLog; //Field offset: 0x140
	[CompilerGenerated]
	private bool <EnableMetrics>k__BackingField; //Field offset: 0x148
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 2})]
	private Func<SentryMetric, SentryMetric> _beforeSendMetric; //Field offset: 0x150
	private int _maxQueueItems; //Field offset: 0x158
	private int _maxCacheItems; //Field offset: 0x15C
	[CompilerGenerated]
	private TimeSpan <ShutdownTimeout>k__BackingField; //Field offset: 0x160
	[CompilerGenerated]
	private TimeSpan <FlushTimeout>k__BackingField; //Field offset: 0x168
	[CompilerGenerated]
	private DecompressionMethods <DecompressionMethods>k__BackingField; //Field offset: 0x170
	[CompilerGenerated]
	private CompressionLevel <RequestBodyCompressionLevel>k__BackingField; //Field offset: 0x174
	[CompilerGenerated]
	private bool <RequestBodyCompressionBuffered>k__BackingField; //Field offset: 0x178
	[CompilerGenerated]
	private bool <SendClientReports>k__BackingField; //Field offset: 0x179
	[CompilerGenerated]
	[Nullable(2)]
	private IWebProxy <HttpProxy>k__BackingField; //Field offset: 0x180
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private Func<HttpMessageHandler> <CreateHttpMessageHandler>k__BackingField; //Field offset: 0x188
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private Action<HttpClient> <ConfigureClient>k__BackingField; //Field offset: 0x190
	private bool _debug; //Field offset: 0x198
	[CompilerGenerated]
	private SentryLevel <DiagnosticLevel>k__BackingField; //Field offset: 0x19A
	[Nullable(2)]
	private IDiagnosticLogger _diagnosticLogger; //Field offset: 0x1A0
	[CompilerGenerated]
	private ReportAssembliesMode <ReportAssembliesMode>k__BackingField; //Field offset: 0x1A8
	[CompilerGenerated]
	private DeduplicateMode <DeduplicateMode>k__BackingField; //Field offset: 0x1AC
	[CompilerGenerated]
	[Nullable(2)]
	private string <CacheDirectoryPath>k__BackingField; //Field offset: 0x1B0
	[CompilerGenerated]
	private bool <CaptureFailedRequests>k__BackingField; //Field offset: 0x1B8
	[CompilerGenerated]
	private IList<HttpStatusCodeRange> <FailedRequestStatusCodes>k__BackingField; //Field offset: 0x1C0
	[CompilerGenerated]
	private IList<HttpStatusCodeRange> <TraceIgnoreStatusCodes>k__BackingField; //Field offset: 0x1C8
	private Lazy<IList`1<StringOrRegex>> _failedRequestTargets; //Field offset: 0x1D0
	[Nullable(2)]
	private IFileSystem _fileSystem; //Field offset: 0x1D8
	[CompilerGenerated]
	private bool <DisableFileWrite>k__BackingField; //Field offset: 0x1E0
	[CompilerGenerated]
	private TimeSpan <InitCacheFlushTimeout>k__BackingField; //Field offset: 0x1E8
	private Nullable<Double> _tracesSampleRate; //Field offset: 0x1F0
	private Nullable<Double> _profilesSampleRate; //Field offset: 0x200
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private Func<TransactionSamplingContext, Nullable`1<Double>> <TracesSampler>k__BackingField; //Field offset: 0x210
	private IList<StringOrRegex> _tracePropagationTargets; //Field offset: 0x218
	[CompilerGenerated]
	private bool <PropagateTraceparent>k__BackingField; //Field offset: 0x220
	[CompilerGenerated]
	private bool <StrictTraceContinuation>k__BackingField; //Field offset: 0x221
	[CompilerGenerated]
	[Nullable(2)]
	private string <OrgId>k__BackingField; //Field offset: 0x228
	[CompilerGenerated]
	[Nullable(2)]
	private ITransactionProfilerFactory <TransactionProfilerFactory>k__BackingField; //Field offset: 0x230
	private Nullable<StackTraceMode> _stackTraceMode; //Field offset: 0x238
	private readonly List<ISdkIntegration> _integrations; //Field offset: 0x240
	[CompilerGenerated]
	private long <MaxAttachmentSize>k__BackingField; //Field offset: 0x248
	[CompilerGenerated]
	private StartupTimeDetectionMode <DetectStartupTime>k__BackingField; //Field offset: 0x250
	[CompilerGenerated]
	private TimeSpan <AutoSessionTrackingInterval>k__BackingField; //Field offset: 0x258
	[CompilerGenerated]
	private bool <AutoSessionTracking>k__BackingField; //Field offset: 0x260
	[CompilerGenerated]
	private bool <UseAsyncFileIO>k__BackingField; //Field offset: 0x261
	[CompilerGenerated]
	[Nullable(2)]
	private Func<Boolean> <CrashedLastRun>k__BackingField; //Field offset: 0x268
	[CompilerGenerated]
	private Instrumenter <Instrumenter>k__BackingField; //Field offset: 0x270
	[CompilerGenerated]
	private bool <DisableSentryTracing>k__BackingField; //Field offset: 0x274
	[CompilerGenerated]
	[Nullable(2)]
	private IExternalPropagationContext <ExternalPropagationContext>k__BackingField; //Field offset: 0x278
	[CompilerGenerated]
	private bool <DisableSentryHttpMessageHandler>k__BackingField; //Field offset: 0x280
	[CompilerGenerated]
	[Nullable(2)]
	private INetworkStatusListener <NetworkStatusListener>k__BackingField; //Field offset: 0x288
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 2})]
	private Func<String, PEReader> <AssemblyReader>k__BackingField; //Field offset: 0x290
	[CompilerGenerated]
	private string <SpotlightUrl>k__BackingField; //Field offset: 0x298
	[CompilerGenerated]
	private bool <EnableSpotlight>k__BackingField; //Field offset: 0x2A0
	[CompilerGenerated]
	private SettingLocator <SettingLocator>k__BackingField; //Field offset: 0x2A8
	[CompilerGenerated]
	private bool <InitNativeSdks>k__BackingField; //Field offset: 0x2B0
	[CompilerGenerated]
	private List<Action`1<IHub>> <PostInitCallbacks>k__BackingField; //Field offset: 0x2B8

	[CLSCompliant(False)]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 2})]
	public Func<String, PEReader> AssemblyReader
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public bool AttachStacktrace
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool AutoSessionTracking
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public TimeSpan AutoSessionTrackingInterval
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[Nullable(2)]
	public IBackgroundWorker BackgroundWorker
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 19
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1, 2})]
	internal Func<Breadcrumb, SentryHint, Breadcrumb> BeforeBreadcrumbInternal
	{
		internal get { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1, 2})]
	internal Func<SentryEvent, SentryHint, SentryEvent> BeforeSendInternal
	{
		internal get { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 2})]
	internal Func<SentryLog, SentryLog> BeforeSendLogInternal
	{
		internal get { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 2})]
	internal Func<SentryMetric, SentryMetric> BeforeSendMetricInternal
	{
		internal get { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1, 2})]
	internal Func<SentryTransaction, SentryHint, SentryTransaction> BeforeSendTransactionInternal
	{
		internal get { } //Length: 8
	}

	[Nullable(2)]
	public string CacheDirectoryPath
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 19
	}

	public bool CaptureFailedRequests
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	internal IClientReportRecorder ClientReportRecorder
	{
		internal get { } //Length: 68
		internal set { } //Length: 248
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public Action<HttpClient> ConfigureClient
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	[Nullable(2)]
	public Func<Boolean> CrashedLastRun
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 19
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public Func<HttpMessageHandler> CreateHttpMessageHandler
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public bool Debug
	{
		 get { } //Length: 27
		 set { } //Length: 39
	}

	public DecompressionMethods DecompressionMethods
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public DeduplicateMode DeduplicateMode
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public internal Dictionary<String, String> DefaultTags
	{
		 get { } //Length: 123
		internal set { } //Length: 13
	}

	public StartupTimeDetectionMode DetectStartupTime
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public SentryLevel DiagnosticLevel
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[Nullable(2)]
	public IDiagnosticLogger DiagnosticLogger
	{
		[NullableContext(2)]
		 get { } //Length: 68
		[NullableContext(2)]
		 set { } //Length: 230
	}

	public bool DisableFileWrite
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool DisableSentryHttpMessageHandler
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	internal bool DisableSentryTracing
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 7
	}

	[Nullable(2)]
	public string Distribution
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 19
	}

	[Nullable(2)]
	public string Dsn
	{
		[NullableContext(2)]
		 get { } //Length: 8
		[NullableContext(2)]
		 set { } //Length: 58
	}

	public bool EnableBackpressureHandling
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool EnableLogs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool EnableMetrics
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool EnableScopeSync
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool EnableSpotlight
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	[Nullable(2)]
	public string Environment
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 19
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1, 1})]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Type", "Lazy"})]
	internal List<ValueTuple`2<Type, Lazy`1<ISentryEventProcessor>>> EventProcessors
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	internal List<Func`1<IEnumerable`1<ISentryEventProcessor>>> EventProcessorsProviders
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	internal List<IExceptionFilter> ExceptionFilters
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 19
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1, 1})]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Type", "Lazy"})]
	internal List<ValueTuple`2<Type, Lazy`1<ISentryEventExceptionProcessor>>> ExceptionProcessors
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	internal List<Func`1<IEnumerable`1<ISentryEventExceptionProcessor>>> ExceptionProcessorsProviders
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 19
	}

	[Nullable(2)]
	internal IExternalPropagationContext ExternalPropagationContext
	{
		[CompilerGenerated]
		[NullableContext(2)]
		internal get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		internal set { } //Length: 19
	}

	public IList<HttpStatusCodeRange> FailedRequestStatusCodes
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IList<StringOrRegex> FailedRequestTargets
	{
		 get { } //Length: 71
		 set { } //Length: 191
	}

	internal IFileSystem FileSystem
	{
		internal get { } //Length: 162
		internal set { } //Length: 19
	}

	public TimeSpan FlushTimeout
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[Nullable(2)]
	public IWebProxy HttpProxy
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 19
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	internal List<StringOrRegex> InAppExclude
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 19
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	internal List<StringOrRegex> InAppInclude
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 19
	}

	public TimeSpan InitCacheFlushTimeout
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal bool InitNativeSdks
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 7
	}

	[Nullable(2)]
	internal string InstallationId
	{
		[NullableContext(2)]
		internal get { } //Length: 68
	}

	internal Instrumenter Instrumenter
	{
		[CompilerGenerated]
		internal get { } //Length: 7
		[CompilerGenerated]
		internal set { } //Length: 7
	}

	internal IEnumerable<ISdkIntegration> Integrations
	{
		[IteratorStateMachine(typeof(<get_Integrations>d__66))]
		internal get { } //Length: 113
	}

	public bool IsEnvironmentUser
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool IsGlobalModeEnabled
	{
		 get { } //Length: 185
		 set { } //Length: 91
	}

	internal bool IsPerformanceMonitoringEnabled
	{
		internal get { } //Length: 108
	}

	internal bool IsProfilingEnabled
	{
		internal get { } //Length: 168
	}

	public bool JsonPreserveReferences
	{
		 get { } //Length: 138
		 set { } //Length: 143
	}

	public long MaxAttachmentSize
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public int MaxBreadcrumbs
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public int MaxCacheItems
	{
		 get { } //Length: 7
		 set { } //Length: 173
	}

	public int MaxQueueItems
	{
		 get { } //Length: 7
		 set { } //Length: 173
	}

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Nullable(2)]
	public INetworkStatusListener NetworkStatusListener
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 19
	}

	[Nullable(2)]
	public string OrgId
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 19
	}

	internal Dsn ParsedDsn
	{
		internal get { } //Length: 79
	}

	internal List<Action`1<IHub>> PostInitCallbacks
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 19
	}

	public Nullable<Double> ProfilesSampleRate
	{
		 get { } //Length: 14
		 set { } //Length: 251
	}

	public bool PropagateTraceparent
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	[Nullable(2)]
	public string Release
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 19
	}

	public ReportAssembliesMode ReportAssembliesMode
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool RequestBodyCompressionBuffered
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public CompressionLevel RequestBodyCompressionLevel
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public Nullable<Single> SampleRate
	{
		 get { } //Length: 8
		 set { } //Length: 228
	}

	[Nullable(2)]
	public IScopeObserver ScopeObserver
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 5
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 13
	}

	[Nullable(2)]
	internal IScopeStackContainer ScopeStackContainer
	{
		[CompilerGenerated]
		[NullableContext(2)]
		internal get { } //Length: 5
		[CompilerGenerated]
		[NullableContext(2)]
		internal set { } //Length: 13
	}

	public bool SendClientReports
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool SendDefaultPii
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	[Nullable(2)]
	internal ISentryHttpClientFactory SentryHttpClientFactory
	{
		[CompilerGenerated]
		[NullableContext(2)]
		internal get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		internal set { } //Length: 19
	}

	public ISentryScopeStateProcessor SentryScopeStateProcessor
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	internal ISentryStackTraceFactory SentryStackTraceFactory
	{
		internal get { } //Length: 68
		internal set { } //Length: 248
	}

	internal int SentryVersion
	{
		[CompilerGenerated]
		internal get { } //Length: 4
	}

	[Nullable(2)]
	public string ServerName
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 19
	}

	internal SettingLocator SettingLocator
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 19
	}

	public TimeSpan ShutdownTimeout
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string SpotlightUrl
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public StackTraceMode StackTraceMode
	{
		 get { } //Length: 423
		 set { } //Length: 94
	}

	public bool StrictTraceContinuation
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public IList<StringOrRegex> TagFilters
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IList<HttpStatusCodeRange> TraceIgnoreStatusCodes
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IList<StringOrRegex> TracePropagationTargets
	{
		 get { } //Length: 8
		 set { } //Length: 91
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public Func<TransactionSamplingContext, Nullable`1<Double>> TracesSampler
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public Nullable<Double> TracesSampleRate
	{
		 get { } //Length: 14
		 set { } //Length: 251
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	internal List<ISentryTransactionProcessor> TransactionProcessors
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	internal List<Func`1<IEnumerable`1<ISentryTransactionProcessor>>> TransactionProcessorsProviders
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 16
	}

	[Nullable(2)]
	internal ITransactionProfilerFactory TransactionProfilerFactory
	{
		[CompilerGenerated]
		[NullableContext(2)]
		internal get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		internal set { } //Length: 19
	}

	[Nullable(2)]
	public ITransport Transport
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 5
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 13
	}

	public bool UseAsyncFileIO
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public SentryOptions() { }

	[CompilerGenerated]
	[NullableContext(2)]
	private string <.ctor>b__388_0() { }

	[CompilerGenerated]
	private IClientReportRecorder <.ctor>b__388_1() { }

	[CompilerGenerated]
	private ISentryEventExceptionProcessor <.ctor>b__388_10() { }

	[CompilerGenerated]
	private IEnumerable<ISentryEventExceptionProcessor> <.ctor>b__388_11() { }

	[CompilerGenerated]
	private ISentryStackTraceFactory <.ctor>b__388_2() { }

	[CompilerGenerated]
	private string <.ctor>b__388_4() { }

	[CompilerGenerated]
	private IEnumerable<ISentryTransactionProcessor> <.ctor>b__388_5() { }

	[CompilerGenerated]
	private ISentryEventProcessor <.ctor>b__388_6() { }

	[CompilerGenerated]
	private ISentryEventProcessor <.ctor>b__388_7() { }

	[CompilerGenerated]
	private IEnumerable<ISentryEventProcessor> <.ctor>b__388_8() { }

	[CompilerGenerated]
	private ISentryStackTraceFactory <.ctor>g__SentryStackTraceFactoryAccessor|388_3() { }

	public void AddEventProcessor(ISentryEventProcessor processor) { }

	public void AddEventProcessorProvider(Func<IEnumerable`1<ISentryEventProcessor>> processorProvider) { }

	public void AddEventProcessors(IEnumerable<ISentryEventProcessor> processors) { }

	public void AddExceptionFilter(IExceptionFilter exceptionFilter) { }

	[NullableContext(0)]
	public void AddExceptionFilterForType() { }

	public void AddExceptionProcessor(ISentryEventExceptionProcessor processor) { }

	public void AddExceptionProcessorProvider(Func<IEnumerable`1<ISentryEventExceptionProcessor>> processorProvider) { }

	public void AddExceptionProcessors(IEnumerable<ISentryEventExceptionProcessor> processors) { }

	public void AddInAppExclude(Regex regex) { }

	public void AddInAppExclude(string prefix) { }

	public void AddInAppExcludeRegex(string pattern) { }

	public void AddInAppInclude(string prefix) { }

	public void AddInAppInclude(Regex regex) { }

	public void AddInAppIncludeRegex(string pattern) { }

	public void AddIntegration(ISdkIntegration integration) { }

	public void AddJsonConverter(JsonConverter converter) { }

	public void AddJsonSerializerContext(Func<JsonSerializerOptions, T> contextBuilder) { }

	public void AddTransactionProcessor(ISentryTransactionProcessor processor) { }

	public void AddTransactionProcessorProvider(Func<IEnumerable`1<ISentryTransactionProcessor>> processorProvider) { }

	public void AddTransactionProcessors(IEnumerable<ISentryTransactionProcessor> processors) { }

	public void ApplyDefaultTags(IHasTags hasTags) { }

	internal HttpRequestMessage CreateHttpRequest(HttpContent content) { }

	public void DisableAppDomainProcessExitFlush() { }

	public void DisableAppDomainUnhandledExceptionCapture() { }

	public void DisableDuplicateEventDetection() { }

	public void DisableUnobservedTaskExceptionCapture() { }

	[CompilerGenerated]
	public Func<String, PEReader> get_AssemblyReader() { }

	[CompilerGenerated]
	public bool get_AttachStacktrace() { }

	[CompilerGenerated]
	public bool get_AutoSessionTracking() { }

	[CompilerGenerated]
	public TimeSpan get_AutoSessionTrackingInterval() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public IBackgroundWorker get_BackgroundWorker() { }

	internal Func<Breadcrumb, SentryHint, Breadcrumb> get_BeforeBreadcrumbInternal() { }

	internal Func<SentryEvent, SentryHint, SentryEvent> get_BeforeSendInternal() { }

	internal Func<SentryLog, SentryLog> get_BeforeSendLogInternal() { }

	internal Func<SentryMetric, SentryMetric> get_BeforeSendMetricInternal() { }

	internal Func<SentryTransaction, SentryHint, SentryTransaction> get_BeforeSendTransactionInternal() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_CacheDirectoryPath() { }

	[CompilerGenerated]
	public bool get_CaptureFailedRequests() { }

	internal IClientReportRecorder get_ClientReportRecorder() { }

	[CompilerGenerated]
	public Action<HttpClient> get_ConfigureClient() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public Func<Boolean> get_CrashedLastRun() { }

	[CompilerGenerated]
	public Func<HttpMessageHandler> get_CreateHttpMessageHandler() { }

	public bool get_Debug() { }

	[CompilerGenerated]
	public DecompressionMethods get_DecompressionMethods() { }

	[CompilerGenerated]
	public DeduplicateMode get_DeduplicateMode() { }

	public Dictionary<String, String> get_DefaultTags() { }

	[CompilerGenerated]
	public StartupTimeDetectionMode get_DetectStartupTime() { }

	[CompilerGenerated]
	public SentryLevel get_DiagnosticLevel() { }

	[NullableContext(2)]
	public IDiagnosticLogger get_DiagnosticLogger() { }

	[CompilerGenerated]
	public bool get_DisableFileWrite() { }

	[CompilerGenerated]
	public bool get_DisableSentryHttpMessageHandler() { }

	[CompilerGenerated]
	internal bool get_DisableSentryTracing() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_Distribution() { }

	[NullableContext(2)]
	public string get_Dsn() { }

	[CompilerGenerated]
	public bool get_EnableBackpressureHandling() { }

	[CompilerGenerated]
	public bool get_EnableLogs() { }

	[CompilerGenerated]
	public bool get_EnableMetrics() { }

	[CompilerGenerated]
	public bool get_EnableScopeSync() { }

	[CompilerGenerated]
	public bool get_EnableSpotlight() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_Environment() { }

	[CompilerGenerated]
	internal List<ValueTuple`2<Type, Lazy`1<ISentryEventProcessor>>> get_EventProcessors() { }

	[CompilerGenerated]
	internal List<Func`1<IEnumerable`1<ISentryEventProcessor>>> get_EventProcessorsProviders() { }

	[CompilerGenerated]
	internal List<IExceptionFilter> get_ExceptionFilters() { }

	[CompilerGenerated]
	internal List<ValueTuple`2<Type, Lazy`1<ISentryEventExceptionProcessor>>> get_ExceptionProcessors() { }

	[CompilerGenerated]
	internal List<Func`1<IEnumerable`1<ISentryEventExceptionProcessor>>> get_ExceptionProcessorsProviders() { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal IExternalPropagationContext get_ExternalPropagationContext() { }

	[CompilerGenerated]
	public IList<HttpStatusCodeRange> get_FailedRequestStatusCodes() { }

	public IList<StringOrRegex> get_FailedRequestTargets() { }

	internal IFileSystem get_FileSystem() { }

	[CompilerGenerated]
	public TimeSpan get_FlushTimeout() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public IWebProxy get_HttpProxy() { }

	[CompilerGenerated]
	internal List<StringOrRegex> get_InAppExclude() { }

	[CompilerGenerated]
	internal List<StringOrRegex> get_InAppInclude() { }

	[CompilerGenerated]
	public TimeSpan get_InitCacheFlushTimeout() { }

	[CompilerGenerated]
	internal bool get_InitNativeSdks() { }

	[NullableContext(2)]
	internal string get_InstallationId() { }

	[CompilerGenerated]
	internal Instrumenter get_Instrumenter() { }

	[IteratorStateMachine(typeof(<get_Integrations>d__66))]
	internal IEnumerable<ISdkIntegration> get_Integrations() { }

	[CompilerGenerated]
	public bool get_IsEnvironmentUser() { }

	public bool get_IsGlobalModeEnabled() { }

	internal bool get_IsPerformanceMonitoringEnabled() { }

	internal bool get_IsProfilingEnabled() { }

	public bool get_JsonPreserveReferences() { }

	[CompilerGenerated]
	public long get_MaxAttachmentSize() { }

	[CompilerGenerated]
	public int get_MaxBreadcrumbs() { }

	public int get_MaxCacheItems() { }

	public int get_MaxQueueItems() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public INetworkStatusListener get_NetworkStatusListener() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_OrgId() { }

	internal Dsn get_ParsedDsn() { }

	[CompilerGenerated]
	internal List<Action`1<IHub>> get_PostInitCallbacks() { }

	public Nullable<Double> get_ProfilesSampleRate() { }

	[CompilerGenerated]
	public bool get_PropagateTraceparent() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_Release() { }

	[CompilerGenerated]
	public ReportAssembliesMode get_ReportAssembliesMode() { }

	[CompilerGenerated]
	public bool get_RequestBodyCompressionBuffered() { }

	[CompilerGenerated]
	public CompressionLevel get_RequestBodyCompressionLevel() { }

	public Nullable<Single> get_SampleRate() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public IScopeObserver get_ScopeObserver() { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal IScopeStackContainer get_ScopeStackContainer() { }

	[CompilerGenerated]
	public bool get_SendClientReports() { }

	[CompilerGenerated]
	public bool get_SendDefaultPii() { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal ISentryHttpClientFactory get_SentryHttpClientFactory() { }

	[CompilerGenerated]
	public ISentryScopeStateProcessor get_SentryScopeStateProcessor() { }

	internal ISentryStackTraceFactory get_SentryStackTraceFactory() { }

	[CompilerGenerated]
	internal int get_SentryVersion() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_ServerName() { }

	[CompilerGenerated]
	internal SettingLocator get_SettingLocator() { }

	[CompilerGenerated]
	public TimeSpan get_ShutdownTimeout() { }

	[CompilerGenerated]
	public string get_SpotlightUrl() { }

	public StackTraceMode get_StackTraceMode() { }

	[CompilerGenerated]
	public bool get_StrictTraceContinuation() { }

	[CompilerGenerated]
	public IList<StringOrRegex> get_TagFilters() { }

	[CompilerGenerated]
	public IList<HttpStatusCodeRange> get_TraceIgnoreStatusCodes() { }

	public IList<StringOrRegex> get_TracePropagationTargets() { }

	[CompilerGenerated]
	public Func<TransactionSamplingContext, Nullable`1<Double>> get_TracesSampler() { }

	public Nullable<Double> get_TracesSampleRate() { }

	[CompilerGenerated]
	internal List<ISentryTransactionProcessor> get_TransactionProcessors() { }

	[CompilerGenerated]
	internal List<Func`1<IEnumerable`1<ISentryTransactionProcessor>>> get_TransactionProcessorsProviders() { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal ITransactionProfilerFactory get_TransactionProfilerFactory() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public ITransport get_Transport() { }

	[CompilerGenerated]
	public bool get_UseAsyncFileIO() { }

	public IEnumerable<ISentryEventProcessor> GetAllEventProcessors() { }

	public IEnumerable<ISentryEventExceptionProcessor> GetAllExceptionProcessors() { }

	public IEnumerable<ISentryTransactionProcessor> GetAllTransactionProcessors() { }

	internal static List<StringOrRegex> GetDefaultInAppExclude() { }

	[NullableContext(2)]
	internal string GetEffectiveOrgId() { }

	internal HttpClient GetHttpClient() { }

	[NullableContext(2)]
	internal bool HasIntegration() { }

	[NullableContext(2)]
	internal bool IsSentryRequest(string requestUri) { }

	[NullableContext(2)]
	internal bool IsSentryRequest(Uri requestUri) { }

	internal void LogDiagnosticWarning() { }

	internal void RemoveDefaultIntegration(DefaultIntegrations defaultIntegrations) { }

	[NullableContext(0)]
	public void RemoveEventProcessor() { }

	[NullableContext(0)]
	public void RemoveExceptionFilter() { }

	[NullableContext(0)]
	public void RemoveIntegration() { }

	[NullableContext(0)]
	public void RemoveTransactionProcessor() { }

	[CompilerGenerated]
	public void set_AssemblyReader(Func<String, PEReader> value) { }

	[CompilerGenerated]
	public void set_AttachStacktrace(bool value) { }

	[CompilerGenerated]
	public void set_AutoSessionTracking(bool value) { }

	[CompilerGenerated]
	public void set_AutoSessionTrackingInterval(TimeSpan value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_BackgroundWorker(IBackgroundWorker value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_CacheDirectoryPath(string value) { }

	[CompilerGenerated]
	public void set_CaptureFailedRequests(bool value) { }

	internal void set_ClientReportRecorder(IClientReportRecorder value) { }

	[CompilerGenerated]
	public void set_ConfigureClient(Action<HttpClient> value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_CrashedLastRun(Func<Boolean> value) { }

	[CompilerGenerated]
	public void set_CreateHttpMessageHandler(Func<HttpMessageHandler> value) { }

	public void set_Debug(bool value) { }

	[CompilerGenerated]
	public void set_DecompressionMethods(DecompressionMethods value) { }

	[CompilerGenerated]
	public void set_DeduplicateMode(DeduplicateMode value) { }

	internal void set_DefaultTags(Dictionary<String, String> value) { }

	[CompilerGenerated]
	public void set_DetectStartupTime(StartupTimeDetectionMode value) { }

	[CompilerGenerated]
	public void set_DiagnosticLevel(SentryLevel value) { }

	[NullableContext(2)]
	public void set_DiagnosticLogger(IDiagnosticLogger value) { }

	[CompilerGenerated]
	public void set_DisableFileWrite(bool value) { }

	[CompilerGenerated]
	public void set_DisableSentryHttpMessageHandler(bool value) { }

	[CompilerGenerated]
	internal void set_DisableSentryTracing(bool value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_Distribution(string value) { }

	[NullableContext(2)]
	public void set_Dsn(string value) { }

	[CompilerGenerated]
	public void set_EnableBackpressureHandling(bool value) { }

	[CompilerGenerated]
	public void set_EnableLogs(bool value) { }

	[CompilerGenerated]
	public void set_EnableMetrics(bool value) { }

	[CompilerGenerated]
	public void set_EnableScopeSync(bool value) { }

	[CompilerGenerated]
	public void set_EnableSpotlight(bool value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_Environment(string value) { }

	[CompilerGenerated]
	internal void set_EventProcessors(List<ValueTuple`2<Type, Lazy`1<ISentryEventProcessor>>> value) { }

	[CompilerGenerated]
	internal void set_EventProcessorsProviders(List<Func`1<IEnumerable`1<ISentryEventProcessor>>> value) { }

	[CompilerGenerated]
	internal void set_ExceptionFilters(List<IExceptionFilter> value) { }

	[CompilerGenerated]
	internal void set_ExceptionProcessors(List<ValueTuple`2<Type, Lazy`1<ISentryEventExceptionProcessor>>> value) { }

	[CompilerGenerated]
	internal void set_ExceptionProcessorsProviders(List<Func`1<IEnumerable`1<ISentryEventExceptionProcessor>>> value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal void set_ExternalPropagationContext(IExternalPropagationContext value) { }

	[CompilerGenerated]
	public void set_FailedRequestStatusCodes(IList<HttpStatusCodeRange> value) { }

	public void set_FailedRequestTargets(IList<StringOrRegex> value) { }

	internal void set_FileSystem(IFileSystem value) { }

	[CompilerGenerated]
	public void set_FlushTimeout(TimeSpan value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_HttpProxy(IWebProxy value) { }

	[CompilerGenerated]
	internal void set_InAppExclude(List<StringOrRegex> value) { }

	[CompilerGenerated]
	internal void set_InAppInclude(List<StringOrRegex> value) { }

	[CompilerGenerated]
	public void set_InitCacheFlushTimeout(TimeSpan value) { }

	[CompilerGenerated]
	internal void set_InitNativeSdks(bool value) { }

	[CompilerGenerated]
	internal void set_Instrumenter(Instrumenter value) { }

	[CompilerGenerated]
	public void set_IsEnvironmentUser(bool value) { }

	public void set_IsGlobalModeEnabled(bool value) { }

	public void set_JsonPreserveReferences(bool value) { }

	[CompilerGenerated]
	public void set_MaxAttachmentSize(long value) { }

	[CompilerGenerated]
	public void set_MaxBreadcrumbs(int value) { }

	public void set_MaxCacheItems(int value) { }

	public void set_MaxQueueItems(int value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_NetworkStatusListener(INetworkStatusListener value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_OrgId(string value) { }

	[CompilerGenerated]
	internal void set_PostInitCallbacks(List<Action`1<IHub>> value) { }

	public void set_ProfilesSampleRate(Nullable<Double> value) { }

	[CompilerGenerated]
	public void set_PropagateTraceparent(bool value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_Release(string value) { }

	[CompilerGenerated]
	public void set_ReportAssembliesMode(ReportAssembliesMode value) { }

	[CompilerGenerated]
	public void set_RequestBodyCompressionBuffered(bool value) { }

	[CompilerGenerated]
	public void set_RequestBodyCompressionLevel(CompressionLevel value) { }

	public void set_SampleRate(Nullable<Single> value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_ScopeObserver(IScopeObserver value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal void set_ScopeStackContainer(IScopeStackContainer value) { }

	[CompilerGenerated]
	public void set_SendClientReports(bool value) { }

	[CompilerGenerated]
	public void set_SendDefaultPii(bool value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal void set_SentryHttpClientFactory(ISentryHttpClientFactory value) { }

	[CompilerGenerated]
	public void set_SentryScopeStateProcessor(ISentryScopeStateProcessor value) { }

	internal void set_SentryStackTraceFactory(ISentryStackTraceFactory value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_ServerName(string value) { }

	[CompilerGenerated]
	internal void set_SettingLocator(SettingLocator value) { }

	[CompilerGenerated]
	public void set_ShutdownTimeout(TimeSpan value) { }

	[CompilerGenerated]
	public void set_SpotlightUrl(string value) { }

	public void set_StackTraceMode(StackTraceMode value) { }

	[CompilerGenerated]
	public void set_StrictTraceContinuation(bool value) { }

	[CompilerGenerated]
	public void set_TagFilters(IList<StringOrRegex> value) { }

	[CompilerGenerated]
	public void set_TraceIgnoreStatusCodes(IList<HttpStatusCodeRange> value) { }

	public void set_TracePropagationTargets(IList<StringOrRegex> value) { }

	[CompilerGenerated]
	public void set_TracesSampler(Func<TransactionSamplingContext, Nullable`1<Double>> value) { }

	public void set_TracesSampleRate(Nullable<Double> value) { }

	[CompilerGenerated]
	internal void set_TransactionProcessors(List<ISentryTransactionProcessor> value) { }

	[CompilerGenerated]
	internal void set_TransactionProcessorsProviders(List<Func`1<IEnumerable`1<ISentryTransactionProcessor>>> value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal void set_TransactionProfilerFactory(ITransactionProfilerFactory value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_Transport(ITransport value) { }

	[CompilerGenerated]
	public void set_UseAsyncFileIO(bool value) { }

	public void SetBeforeBreadcrumb(Func<Breadcrumb, Breadcrumb> beforeBreadcrumb) { }

	public void SetBeforeBreadcrumb(Func<Breadcrumb, SentryHint, Breadcrumb> beforeBreadcrumb) { }

	public void SetBeforeSend(Func<SentryEvent, SentryEvent> beforeSend) { }

	public void SetBeforeSend(Func<SentryEvent, SentryHint, SentryEvent> beforeSend) { }

	public void SetBeforeSendLog(Func<SentryLog, SentryLog> beforeSendLog) { }

	public void SetBeforeSendMetric(Func<SentryMetric, SentryMetric> beforeSendMetric) { }

	public void SetBeforeSendTransaction(Func<SentryTransaction, SentryTransaction> beforeSendTransaction) { }

	public void SetBeforeSendTransaction(Func<SentryTransaction, SentryHint, SentryTransaction> beforeSendTransaction) { }

	internal void SetupLogging() { }

	[NullableContext(2)]
	internal string TryGetDsnSpecificCacheDirectoryPath() { }

	[NullableContext(2)]
	internal string TryGetProcessSpecificCacheDirectoryPath() { }

	public SentryOptions UseStackTraceFactory(ISentryStackTraceFactory sentryStackTraceFactory) { }

}

