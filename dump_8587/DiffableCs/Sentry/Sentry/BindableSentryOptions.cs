namespace Sentry;

[Nullable(0)]
[NullableContext(2)]
internal class BindableSentryOptions
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<String, StringOrRegex> <>9__208_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<String, StringOrRegex> <>9__208_1; //Field offset: 0x10
		[Nullable(0)]
		public static Func<Int32, HttpStatusCodeRange> <>9__208_2; //Field offset: 0x18
		[Nullable(0)]
		public static Func<String, StringOrRegex> <>9__208_3; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal StringOrRegex <ApplyTo>b__208_0(string s) { }

		[NullableContext(0)]
		internal StringOrRegex <ApplyTo>b__208_1(string s) { }

		internal HttpStatusCodeRange <ApplyTo>b__208_2(int code) { }

		[NullableContext(0)]
		internal StringOrRegex <ApplyTo>b__208_3(string s) { }

	}

	[CompilerGenerated]
	private Nullable<Boolean> <IsGlobalModeEnabled>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Nullable<Boolean> <EnableScopeSync>k__BackingField; //Field offset: 0x12
	[CompilerGenerated]
	private Nullable<Boolean> <EnableBackpressureHandling>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private List<String> <TagFilters>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Nullable<Boolean> <SendDefaultPii>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private Nullable<Boolean> <IsEnvironmentUser>k__BackingField; //Field offset: 0x22
	[CompilerGenerated]
	private string <ServerName>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private Nullable<Boolean> <AttachStacktrace>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private Nullable<Int32> <MaxBreadcrumbs>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private Nullable<Single> <SampleRate>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private string <Release>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private string <Distribution>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private string <Environment>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private string <Dsn>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private Nullable<Boolean> <EnableLogs>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private Nullable<Boolean> <EnableMetrics>k__BackingField; //Field offset: 0x6A
	[CompilerGenerated]
	private Nullable<Int32> <MaxQueueItems>k__BackingField; //Field offset: 0x6C
	[CompilerGenerated]
	private Nullable<Int32> <MaxCacheItems>k__BackingField; //Field offset: 0x74
	[CompilerGenerated]
	private Nullable<TimeSpan> <ShutdownTimeout>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private Nullable<TimeSpan> <FlushTimeout>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private Nullable<DecompressionMethods> <DecompressionMethods>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private Nullable<CompressionLevel> <RequestBodyCompressionLevel>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private Nullable<Boolean> <RequestBodyCompressionBuffered>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private Nullable<Boolean> <SendClientReports>k__BackingField; //Field offset: 0xB2
	[CompilerGenerated]
	private Nullable<Boolean> <Debug>k__BackingField; //Field offset: 0xB4
	[CompilerGenerated]
	private Nullable<SentryLevel> <DiagnosticLevel>k__BackingField; //Field offset: 0xB6
	[CompilerGenerated]
	private Nullable<ReportAssembliesMode> <ReportAssembliesMode>k__BackingField; //Field offset: 0xBC
	[CompilerGenerated]
	private Nullable<DeduplicateMode> <DeduplicateMode>k__BackingField; //Field offset: 0xC4
	[CompilerGenerated]
	private string <CacheDirectoryPath>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private Nullable<Boolean> <CaptureFailedRequests>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private List<String> <FailedRequestTargets>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private List<Int32> <TraceIgnoreStatusCodes>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private Nullable<Boolean> <DisableFileWrite>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private Nullable<TimeSpan> <InitCacheFlushTimeout>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private Dictionary<String, String> <DefaultTags>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	private Nullable<Boolean> <EnableTracing>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	private Nullable<Double> <TracesSampleRate>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private List<String> <TracePropagationTargets>k__BackingField; //Field offset: 0x128
	[CompilerGenerated]
	private Nullable<Boolean> <PropagateTraceparent>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	private Nullable<Boolean> <StrictTraceContinuation>k__BackingField; //Field offset: 0x132
	[CompilerGenerated]
	private string <OrgId>k__BackingField; //Field offset: 0x138
	[CompilerGenerated]
	private Nullable<Double> <ProfilesSampleRate>k__BackingField; //Field offset: 0x140
	[CompilerGenerated]
	private Nullable<StackTraceMode> <StackTraceMode>k__BackingField; //Field offset: 0x150
	[CompilerGenerated]
	private Nullable<Int64> <MaxAttachmentSize>k__BackingField; //Field offset: 0x158
	[CompilerGenerated]
	private Nullable<StartupTimeDetectionMode> <DetectStartupTime>k__BackingField; //Field offset: 0x168
	[CompilerGenerated]
	private Nullable<TimeSpan> <AutoSessionTrackingInterval>k__BackingField; //Field offset: 0x170
	[CompilerGenerated]
	private Nullable<Boolean> <AutoSessionTracking>k__BackingField; //Field offset: 0x180
	[CompilerGenerated]
	private Nullable<Boolean> <UseAsyncFileIO>k__BackingField; //Field offset: 0x182
	[CompilerGenerated]
	private Nullable<Boolean> <DisableSentryHttpMessageHandler>k__BackingField; //Field offset: 0x184
	[CompilerGenerated]
	private Nullable<Boolean> <JsonPreserveReferences>k__BackingField; //Field offset: 0x186
	[CompilerGenerated]
	private Nullable<Boolean> <EnableSpotlight>k__BackingField; //Field offset: 0x188
	[CompilerGenerated]
	private string <SpotlightUrl>k__BackingField; //Field offset: 0x190

	public Nullable<Boolean> AttachStacktrace
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public Nullable<Boolean> AutoSessionTracking
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<TimeSpan> AutoSessionTrackingInterval
	{
		[CompilerGenerated]
		 get { } //Length: 14
		[CompilerGenerated]
		 set { } //Length: 11
	}

	public string CacheDirectoryPath
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public Nullable<Boolean> CaptureFailedRequests
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Boolean> Debug
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<DecompressionMethods> DecompressionMethods
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<DeduplicateMode> DeduplicateMode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	public Dictionary<String, String> DefaultTags
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public Nullable<StartupTimeDetectionMode> DetectStartupTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<SentryLevel> DiagnosticLevel
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public Nullable<Boolean> DisableFileWrite
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Boolean> DisableSentryHttpMessageHandler
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string Distribution
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string Dsn
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Nullable<Boolean> EnableBackpressureHandling
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public Nullable<Boolean> EnableLogs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public Nullable<Boolean> EnableMetrics
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public Nullable<Boolean> EnableScopeSync
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public Nullable<Boolean> EnableSpotlight
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Boolean> EnableTracing
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string Environment
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public List<String> FailedRequestTargets
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public Nullable<TimeSpan> FlushTimeout
	{
		[CompilerGenerated]
		 get { } //Length: 14
		[CompilerGenerated]
		 set { } //Length: 11
	}

	public Nullable<TimeSpan> InitCacheFlushTimeout
	{
		[CompilerGenerated]
		 get { } //Length: 14
		[CompilerGenerated]
		 set { } //Length: 11
	}

	public Nullable<Boolean> IsEnvironmentUser
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public Nullable<Boolean> IsGlobalModeEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public Nullable<Boolean> JsonPreserveReferences
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Int64> MaxAttachmentSize
	{
		[CompilerGenerated]
		 get { } //Length: 14
		[CompilerGenerated]
		 set { } //Length: 11
	}

	public Nullable<Int32> MaxBreadcrumbs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public Nullable<Int32> MaxCacheItems
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public Nullable<Int32> MaxQueueItems
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public string OrgId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public Nullable<Double> ProfilesSampleRate
	{
		[CompilerGenerated]
		 get { } //Length: 14
		[CompilerGenerated]
		 set { } //Length: 11
	}

	public Nullable<Boolean> PropagateTraceparent
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string Release
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Nullable<ReportAssembliesMode> ReportAssembliesMode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Boolean> RequestBodyCompressionBuffered
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<CompressionLevel> RequestBodyCompressionLevel
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Single> SampleRate
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public Nullable<Boolean> SendClientReports
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Boolean> SendDefaultPii
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public string ServerName
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Nullable<TimeSpan> ShutdownTimeout
	{
		[CompilerGenerated]
		 get { } //Length: 14
		[CompilerGenerated]
		 set { } //Length: 11
	}

	public string SpotlightUrl
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public Nullable<StackTraceMode> StackTraceMode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Boolean> StrictTraceContinuation
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public List<String> TagFilters
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public List<Int32> TraceIgnoreStatusCodes
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public List<String> TracePropagationTargets
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public Nullable<Double> TracesSampleRate
	{
		[CompilerGenerated]
		 get { } //Length: 14
		[CompilerGenerated]
		 set { } //Length: 11
	}

	public Nullable<Boolean> UseAsyncFileIO
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public BindableSentryOptions() { }

	[NullableContext(1)]
	public void ApplyTo(SentryOptions options) { }

	[CompilerGenerated]
	public Nullable<Boolean> get_AttachStacktrace() { }

	[CompilerGenerated]
	public Nullable<Boolean> get_AutoSessionTracking() { }

	[CompilerGenerated]
	public Nullable<TimeSpan> get_AutoSessionTrackingInterval() { }

	[CompilerGenerated]
	public string get_CacheDirectoryPath() { }

	[CompilerGenerated]
	public Nullable<Boolean> get_CaptureFailedRequests() { }

	[CompilerGenerated]
	public Nullable<Boolean> get_Debug() { }

	[CompilerGenerated]
	public Nullable<DecompressionMethods> get_DecompressionMethods() { }

	[CompilerGenerated]
	public Nullable<DeduplicateMode> get_DeduplicateMode() { }

	[CompilerGenerated]
	public Dictionary<String, String> get_DefaultTags() { }

	[CompilerGenerated]
	public Nullable<StartupTimeDetectionMode> get_DetectStartupTime() { }

	[CompilerGenerated]
	public Nullable<SentryLevel> get_DiagnosticLevel() { }

	[CompilerGenerated]
	public Nullable<Boolean> get_DisableFileWrite() { }

	[CompilerGenerated]
	public Nullable<Boolean> get_DisableSentryHttpMessageHandler() { }

	[CompilerGenerated]
	public string get_Distribution() { }

	[CompilerGenerated]
	public string get_Dsn() { }

	[CompilerGenerated]
	public Nullable<Boolean> get_EnableBackpressureHandling() { }

	[CompilerGenerated]
	public Nullable<Boolean> get_EnableLogs() { }

	[CompilerGenerated]
	public Nullable<Boolean> get_EnableMetrics() { }

	[CompilerGenerated]
	public Nullable<Boolean> get_EnableScopeSync() { }

	[CompilerGenerated]
	public Nullable<Boolean> get_EnableSpotlight() { }

	[CompilerGenerated]
	public Nullable<Boolean> get_EnableTracing() { }

	[CompilerGenerated]
	public string get_Environment() { }

	[CompilerGenerated]
	public List<String> get_FailedRequestTargets() { }

	[CompilerGenerated]
	public Nullable<TimeSpan> get_FlushTimeout() { }

	[CompilerGenerated]
	public Nullable<TimeSpan> get_InitCacheFlushTimeout() { }

	[CompilerGenerated]
	public Nullable<Boolean> get_IsEnvironmentUser() { }

	[CompilerGenerated]
	public Nullable<Boolean> get_IsGlobalModeEnabled() { }

	[CompilerGenerated]
	public Nullable<Boolean> get_JsonPreserveReferences() { }

	[CompilerGenerated]
	public Nullable<Int64> get_MaxAttachmentSize() { }

	[CompilerGenerated]
	public Nullable<Int32> get_MaxBreadcrumbs() { }

	[CompilerGenerated]
	public Nullable<Int32> get_MaxCacheItems() { }

	[CompilerGenerated]
	public Nullable<Int32> get_MaxQueueItems() { }

	[CompilerGenerated]
	public string get_OrgId() { }

	[CompilerGenerated]
	public Nullable<Double> get_ProfilesSampleRate() { }

	[CompilerGenerated]
	public Nullable<Boolean> get_PropagateTraceparent() { }

	[CompilerGenerated]
	public string get_Release() { }

	[CompilerGenerated]
	public Nullable<ReportAssembliesMode> get_ReportAssembliesMode() { }

	[CompilerGenerated]
	public Nullable<Boolean> get_RequestBodyCompressionBuffered() { }

	[CompilerGenerated]
	public Nullable<CompressionLevel> get_RequestBodyCompressionLevel() { }

	[CompilerGenerated]
	public Nullable<Single> get_SampleRate() { }

	[CompilerGenerated]
	public Nullable<Boolean> get_SendClientReports() { }

	[CompilerGenerated]
	public Nullable<Boolean> get_SendDefaultPii() { }

	[CompilerGenerated]
	public string get_ServerName() { }

	[CompilerGenerated]
	public Nullable<TimeSpan> get_ShutdownTimeout() { }

	[CompilerGenerated]
	public string get_SpotlightUrl() { }

	[CompilerGenerated]
	public Nullable<StackTraceMode> get_StackTraceMode() { }

	[CompilerGenerated]
	public Nullable<Boolean> get_StrictTraceContinuation() { }

	[CompilerGenerated]
	public List<String> get_TagFilters() { }

	[CompilerGenerated]
	public List<Int32> get_TraceIgnoreStatusCodes() { }

	[CompilerGenerated]
	public List<String> get_TracePropagationTargets() { }

	[CompilerGenerated]
	public Nullable<Double> get_TracesSampleRate() { }

	[CompilerGenerated]
	public Nullable<Boolean> get_UseAsyncFileIO() { }

	[CompilerGenerated]
	public void set_AttachStacktrace(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public void set_AutoSessionTracking(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public void set_AutoSessionTrackingInterval(Nullable<TimeSpan> value) { }

	[CompilerGenerated]
	public void set_CacheDirectoryPath(string value) { }

	[CompilerGenerated]
	public void set_CaptureFailedRequests(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public void set_Debug(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public void set_DecompressionMethods(Nullable<DecompressionMethods> value) { }

	[CompilerGenerated]
	public void set_DeduplicateMode(Nullable<DeduplicateMode> value) { }

	[CompilerGenerated]
	public void set_DefaultTags(Dictionary<String, String> value) { }

	[CompilerGenerated]
	public void set_DetectStartupTime(Nullable<StartupTimeDetectionMode> value) { }

	[CompilerGenerated]
	public void set_DiagnosticLevel(Nullable<SentryLevel> value) { }

	[CompilerGenerated]
	public void set_DisableFileWrite(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public void set_DisableSentryHttpMessageHandler(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public void set_Distribution(string value) { }

	[CompilerGenerated]
	public void set_Dsn(string value) { }

	[CompilerGenerated]
	public void set_EnableBackpressureHandling(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public void set_EnableLogs(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public void set_EnableMetrics(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public void set_EnableScopeSync(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public void set_EnableSpotlight(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public void set_EnableTracing(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public void set_Environment(string value) { }

	[CompilerGenerated]
	public void set_FailedRequestTargets(List<String> value) { }

	[CompilerGenerated]
	public void set_FlushTimeout(Nullable<TimeSpan> value) { }

	[CompilerGenerated]
	public void set_InitCacheFlushTimeout(Nullable<TimeSpan> value) { }

	[CompilerGenerated]
	public void set_IsEnvironmentUser(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public void set_IsGlobalModeEnabled(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public void set_JsonPreserveReferences(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public void set_MaxAttachmentSize(Nullable<Int64> value) { }

	[CompilerGenerated]
	public void set_MaxBreadcrumbs(Nullable<Int32> value) { }

	[CompilerGenerated]
	public void set_MaxCacheItems(Nullable<Int32> value) { }

	[CompilerGenerated]
	public void set_MaxQueueItems(Nullable<Int32> value) { }

	[CompilerGenerated]
	public void set_OrgId(string value) { }

	[CompilerGenerated]
	public void set_ProfilesSampleRate(Nullable<Double> value) { }

	[CompilerGenerated]
	public void set_PropagateTraceparent(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public void set_Release(string value) { }

	[CompilerGenerated]
	public void set_ReportAssembliesMode(Nullable<ReportAssembliesMode> value) { }

	[CompilerGenerated]
	public void set_RequestBodyCompressionBuffered(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public void set_RequestBodyCompressionLevel(Nullable<CompressionLevel> value) { }

	[CompilerGenerated]
	public void set_SampleRate(Nullable<Single> value) { }

	[CompilerGenerated]
	public void set_SendClientReports(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public void set_SendDefaultPii(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public void set_ServerName(string value) { }

	[CompilerGenerated]
	public void set_ShutdownTimeout(Nullable<TimeSpan> value) { }

	[CompilerGenerated]
	public void set_SpotlightUrl(string value) { }

	[CompilerGenerated]
	public void set_StackTraceMode(Nullable<StackTraceMode> value) { }

	[CompilerGenerated]
	public void set_StrictTraceContinuation(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public void set_TagFilters(List<String> value) { }

	[CompilerGenerated]
	public void set_TraceIgnoreStatusCodes(List<Int32> value) { }

	[CompilerGenerated]
	public void set_TracePropagationTargets(List<String> value) { }

	[CompilerGenerated]
	public void set_TracesSampleRate(Nullable<Double> value) { }

	[CompilerGenerated]
	public void set_UseAsyncFileIO(Nullable<Boolean> value) { }

}

