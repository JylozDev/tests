namespace Sentry.Unity;

[Nullable(0)]
[NullableContext(1)]
public class ScriptableSentryUnityOptions : ScriptableObject
{
	internal const string ConfigRootFolder = "Sentry"; //Field offset: 0x0
	internal const string ConfigName = "SentryOptions"; //Field offset: 0x0
	[CompilerGenerated]
	[SerializeField]
	private bool <Enabled>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[Nullable(2)]
	[SerializeField]
	private string <Dsn>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private bool <CaptureInEditor>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private bool <EnableErrorEventThrottling>k__BackingField; //Field offset: 0x29
	[CompilerGenerated]
	[SerializeField]
	private int <ThrottleDedupeWindow>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	[SerializeField]
	private bool <EnableLogDebouncing>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private int <DebounceTimeLog>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	[SerializeField]
	private int <DebounceTimeWarning>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private int <DebounceTimeError>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	[SerializeField]
	private double <TracesSampleRate>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private bool <AutoStartupTraces>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private bool <AutoSceneLoadTraces>k__BackingField; //Field offset: 0x49
	[CompilerGenerated]
	[SerializeField]
	private bool <AutoAwakeTraces>k__BackingField; //Field offset: 0x4A
	[CompilerGenerated]
	[SerializeField]
	private bool <AutoSessionTracking>k__BackingField; //Field offset: 0x4B
	[CompilerGenerated]
	[SerializeField]
	private int <AutoSessionTrackingInterval>k__BackingField; //Field offset: 0x4C
	[CompilerGenerated]
	[SerializeField]
	private string <ReleaseOverride>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private string <EnvironmentOverride>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private bool <AttachStacktrace>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private bool <AttachScreenshot>k__BackingField; //Field offset: 0x61
	[CompilerGenerated]
	[SerializeField]
	private ScreenshotQuality <ScreenshotQuality>k__BackingField; //Field offset: 0x64
	[CompilerGenerated]
	[SerializeField]
	private int <ScreenshotCompression>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private bool <AttachViewHierarchy>k__BackingField; //Field offset: 0x6C
	[CompilerGenerated]
	[SerializeField]
	private int <MaxViewHierarchyRootObjects>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private int <MaxViewHierarchyObjectChildCount>k__BackingField; //Field offset: 0x74
	[CompilerGenerated]
	[SerializeField]
	private int <MaxViewHierarchyDepth>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private bool <EnableStructuredLogging>k__BackingField; //Field offset: 0x7C
	[CompilerGenerated]
	[SerializeField]
	private bool <StructuredLogOnDebugLog>k__BackingField; //Field offset: 0x7D
	[CompilerGenerated]
	[SerializeField]
	private bool <StructuredLogOnDebugLogWarning>k__BackingField; //Field offset: 0x7E
	[CompilerGenerated]
	[SerializeField]
	private bool <StructuredLogOnDebugLogAssertion>k__BackingField; //Field offset: 0x7F
	[CompilerGenerated]
	[SerializeField]
	private bool <StructuredLogOnDebugLogError>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private bool <StructuredLogOnDebugLogException>k__BackingField; //Field offset: 0x81
	[CompilerGenerated]
	[SerializeField]
	private bool <AddBreadcrumbsWithStructuredLogs>k__BackingField; //Field offset: 0x82
	[CompilerGenerated]
	[SerializeField]
	private bool <BreadcrumbsForLogs>k__BackingField; //Field offset: 0x83
	[CompilerGenerated]
	[SerializeField]
	private bool <BreadcrumbsForWarnings>k__BackingField; //Field offset: 0x84
	[CompilerGenerated]
	[SerializeField]
	private bool <BreadcrumbsForAsserts>k__BackingField; //Field offset: 0x85
	[CompilerGenerated]
	[SerializeField]
	private bool <BreadcrumbsForErrors>k__BackingField; //Field offset: 0x86
	[CompilerGenerated]
	[SerializeField]
	private bool <CaptureLogErrorEvents>k__BackingField; //Field offset: 0x87
	[CompilerGenerated]
	[SerializeField]
	private int <MaxBreadcrumbs>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private ReportAssembliesMode <ReportAssembliesMode>k__BackingField; //Field offset: 0x8C
	[CompilerGenerated]
	[SerializeField]
	private bool <SendDefaultPii>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private bool <IsEnvironmentUser>k__BackingField; //Field offset: 0x91
	[CompilerGenerated]
	[SerializeField]
	private bool <EnableOfflineCaching>k__BackingField; //Field offset: 0x92
	[CompilerGenerated]
	[SerializeField]
	private int <MaxCacheItems>k__BackingField; //Field offset: 0x94
	[CompilerGenerated]
	[SerializeField]
	private int <InitCacheFlushTimeout>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[SerializeField]
	private float <SampleRate>k__BackingField; //Field offset: 0x9C
	[CompilerGenerated]
	[SerializeField]
	private int <ShutdownTimeout>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[SerializeField]
	private int <MaxQueueItems>k__BackingField; //Field offset: 0xA4
	[CompilerGenerated]
	[SerializeField]
	private bool <AnrDetectionEnabled>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[SerializeField]
	private int <AnrTimeout>k__BackingField; //Field offset: 0xAC
	[CompilerGenerated]
	[SerializeField]
	private bool <EnableAppHangTracking>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	[SerializeField]
	private int <AppHangTimeout>k__BackingField; //Field offset: 0xB4
	[CompilerGenerated]
	[SerializeField]
	private bool <CaptureFailedRequests>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	[SerializeField]
	private List<Int32> <FailedRequestStatusCodes>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	[SerializeField]
	private bool <FilterBadGatewayExceptions>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	[SerializeField]
	private bool <FilterWebExceptions>k__BackingField; //Field offset: 0xC9
	[CompilerGenerated]
	[SerializeField]
	private bool <FilterSocketExceptions>k__BackingField; //Field offset: 0xCA
	[CompilerGenerated]
	[SerializeField]
	private bool <IosNativeSupportEnabled>k__BackingField; //Field offset: 0xCB
	[CompilerGenerated]
	[SerializeField]
	private bool <AndroidNativeSupportEnabled>k__BackingField; //Field offset: 0xCC
	[CompilerGenerated]
	[SerializeField]
	private bool <NdkIntegrationEnabled>k__BackingField; //Field offset: 0xCD
	[CompilerGenerated]
	[SerializeField]
	private bool <NdkScopeSyncEnabled>k__BackingField; //Field offset: 0xCE
	[CompilerGenerated]
	[SerializeField]
	private int <PostGenerateGradleProjectCallbackOrder>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	[SerializeField]
	private bool <WindowsNativeSupportEnabled>k__BackingField; //Field offset: 0xD4
	[CompilerGenerated]
	[SerializeField]
	private bool <MacosNativeSupportEnabled>k__BackingField; //Field offset: 0xD5
	[CompilerGenerated]
	[SerializeField]
	private bool <LinuxNativeSupportEnabled>k__BackingField; //Field offset: 0xD6
	[CompilerGenerated]
	[SerializeField]
	private bool <XboxNativeSupportEnabled>k__BackingField; //Field offset: 0xD7
	[CompilerGenerated]
	[SerializeField]
	private bool <PlayStationNativeSupportEnabled>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	[SerializeField]
	private bool <SwitchNativeSupportEnabled>k__BackingField; //Field offset: 0xD9
	[CompilerGenerated]
	[SerializeField]
	private bool <Il2CppLineNumberSupportEnabled>k__BackingField; //Field offset: 0xDA
	[CompilerGenerated]
	[SerializeField]
	private bool <EnableMetrics>k__BackingField; //Field offset: 0xDB
	[CompilerGenerated]
	[SerializeField]
	private ExperimentalSentryUnityOptions <Experimental>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	[Nullable(2)]
	[SerializeField]
	private SentryOptionsConfiguration <OptionsConfiguration>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	[SerializeField]
	private bool <Debug>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	[SerializeField]
	private bool <DebugOnlyInEditor>k__BackingField; //Field offset: 0xF1
	[CompilerGenerated]
	[SerializeField]
	private SentryLevel <DiagnosticLevel>k__BackingField; //Field offset: 0xF2

	public bool AddBreadcrumbsWithStructuredLogs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool AndroidNativeSupportEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool AnrDetectionEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public int AnrTimeout
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public int AppHangTimeout
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool AttachScreenshot
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool AttachStacktrace
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool AttachViewHierarchy
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool AutoAwakeTraces
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool AutoSceneLoadTraces
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool AutoSessionTracking
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int AutoSessionTrackingInterval
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool AutoStartupTraces
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool BreadcrumbsForAsserts
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool BreadcrumbsForErrors
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool BreadcrumbsForLogs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool BreadcrumbsForWarnings
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool CaptureFailedRequests
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool CaptureInEditor
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool CaptureLogErrorEvents
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	[Obsolete("Use EnableThrottling and ThrottleDedupeWindow instead. This property will be removed in a future version.")]
	public int DebounceTimeError
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[Obsolete("Use EnableThrottling and ThrottleDedupeWindow instead. This property will be removed in a future version.")]
	public int DebounceTimeLog
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[Obsolete("Use EnableThrottling and ThrottleDedupeWindow instead. This property will be removed in a future version.")]
	public int DebounceTimeWarning
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool Debug
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool DebugOnlyInEditor
	{
		[CompilerGenerated]
		 get { } //Length: 8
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
	public string Dsn
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 5
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 13
	}

	public bool EnableAppHangTracking
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool Enabled
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool EnableErrorEventThrottling
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[Obsolete("Use EnableThrottling instead. This property will be removed in a future version.")]
	public bool EnableLogDebouncing
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool EnableMetrics
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool EnableOfflineCaching
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool EnableStructuredLogging
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public string EnvironmentOverride
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ExperimentalSentryUnityOptions Experimental
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public List<Int32> FailedRequestStatusCodes
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public bool FilterBadGatewayExceptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool FilterSocketExceptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool FilterWebExceptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool Il2CppLineNumberSupportEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public int InitCacheFlushTimeout
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool IosNativeSupportEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool IsEnvironmentUser
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool LinuxNativeSupportEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool MacosNativeSupportEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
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
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public int MaxQueueItems
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public int MaxViewHierarchyDepth
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int MaxViewHierarchyObjectChildCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int MaxViewHierarchyRootObjects
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool NdkIntegrationEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool NdkScopeSyncEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	[Nullable(2)]
	public SentryOptionsConfiguration OptionsConfiguration
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 19
	}

	public bool PlayStationNativeSupportEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public int PostGenerateGradleProjectCallbackOrder
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public string ReleaseOverride
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ReportAssembliesMode ReportAssembliesMode
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public float SampleRate
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		 set { } //Length: 9
	}

	public int ScreenshotCompression
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ScreenshotQuality ScreenshotQuality
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool SendDefaultPii
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public int ShutdownTimeout
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool StructuredLogOnDebugLog
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool StructuredLogOnDebugLogAssertion
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool StructuredLogOnDebugLogError
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool StructuredLogOnDebugLogException
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool StructuredLogOnDebugLogWarning
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool SwitchNativeSupportEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public int ThrottleDedupeWindow
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public double TracesSampleRate
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public bool WindowsNativeSupportEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool XboxNativeSupportEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public ScriptableSentryUnityOptions() { }

	[CompilerGenerated]
	public bool get_AddBreadcrumbsWithStructuredLogs() { }

	[CompilerGenerated]
	public bool get_AndroidNativeSupportEnabled() { }

	[CompilerGenerated]
	public bool get_AnrDetectionEnabled() { }

	[CompilerGenerated]
	public int get_AnrTimeout() { }

	[CompilerGenerated]
	public int get_AppHangTimeout() { }

	[CompilerGenerated]
	public bool get_AttachScreenshot() { }

	[CompilerGenerated]
	public bool get_AttachStacktrace() { }

	[CompilerGenerated]
	public bool get_AttachViewHierarchy() { }

	[CompilerGenerated]
	public bool get_AutoAwakeTraces() { }

	[CompilerGenerated]
	public bool get_AutoSceneLoadTraces() { }

	[CompilerGenerated]
	public bool get_AutoSessionTracking() { }

	[CompilerGenerated]
	public int get_AutoSessionTrackingInterval() { }

	[CompilerGenerated]
	public bool get_AutoStartupTraces() { }

	[CompilerGenerated]
	public bool get_BreadcrumbsForAsserts() { }

	[CompilerGenerated]
	public bool get_BreadcrumbsForErrors() { }

	[CompilerGenerated]
	public bool get_BreadcrumbsForLogs() { }

	[CompilerGenerated]
	public bool get_BreadcrumbsForWarnings() { }

	[CompilerGenerated]
	public bool get_CaptureFailedRequests() { }

	[CompilerGenerated]
	public bool get_CaptureInEditor() { }

	[CompilerGenerated]
	public bool get_CaptureLogErrorEvents() { }

	[CompilerGenerated]
	public int get_DebounceTimeError() { }

	[CompilerGenerated]
	public int get_DebounceTimeLog() { }

	[CompilerGenerated]
	public int get_DebounceTimeWarning() { }

	[CompilerGenerated]
	public bool get_Debug() { }

	[CompilerGenerated]
	public bool get_DebugOnlyInEditor() { }

	[CompilerGenerated]
	public SentryLevel get_DiagnosticLevel() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_Dsn() { }

	[CompilerGenerated]
	public bool get_EnableAppHangTracking() { }

	[CompilerGenerated]
	public bool get_Enabled() { }

	[CompilerGenerated]
	public bool get_EnableErrorEventThrottling() { }

	[CompilerGenerated]
	public bool get_EnableLogDebouncing() { }

	[CompilerGenerated]
	public bool get_EnableMetrics() { }

	[CompilerGenerated]
	public bool get_EnableOfflineCaching() { }

	[CompilerGenerated]
	public bool get_EnableStructuredLogging() { }

	[CompilerGenerated]
	public string get_EnvironmentOverride() { }

	[CompilerGenerated]
	public ExperimentalSentryUnityOptions get_Experimental() { }

	[CompilerGenerated]
	public List<Int32> get_FailedRequestStatusCodes() { }

	[CompilerGenerated]
	public bool get_FilterBadGatewayExceptions() { }

	[CompilerGenerated]
	public bool get_FilterSocketExceptions() { }

	[CompilerGenerated]
	public bool get_FilterWebExceptions() { }

	[CompilerGenerated]
	public bool get_Il2CppLineNumberSupportEnabled() { }

	[CompilerGenerated]
	public int get_InitCacheFlushTimeout() { }

	[CompilerGenerated]
	public bool get_IosNativeSupportEnabled() { }

	[CompilerGenerated]
	public bool get_IsEnvironmentUser() { }

	[CompilerGenerated]
	public bool get_LinuxNativeSupportEnabled() { }

	[CompilerGenerated]
	public bool get_MacosNativeSupportEnabled() { }

	[CompilerGenerated]
	public int get_MaxBreadcrumbs() { }

	[CompilerGenerated]
	public int get_MaxCacheItems() { }

	[CompilerGenerated]
	public int get_MaxQueueItems() { }

	[CompilerGenerated]
	public int get_MaxViewHierarchyDepth() { }

	[CompilerGenerated]
	public int get_MaxViewHierarchyObjectChildCount() { }

	[CompilerGenerated]
	public int get_MaxViewHierarchyRootObjects() { }

	[CompilerGenerated]
	public bool get_NdkIntegrationEnabled() { }

	[CompilerGenerated]
	public bool get_NdkScopeSyncEnabled() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public SentryOptionsConfiguration get_OptionsConfiguration() { }

	[CompilerGenerated]
	public bool get_PlayStationNativeSupportEnabled() { }

	[CompilerGenerated]
	public int get_PostGenerateGradleProjectCallbackOrder() { }

	[CompilerGenerated]
	public string get_ReleaseOverride() { }

	[CompilerGenerated]
	public ReportAssembliesMode get_ReportAssembliesMode() { }

	[CompilerGenerated]
	public float get_SampleRate() { }

	[CompilerGenerated]
	public int get_ScreenshotCompression() { }

	[CompilerGenerated]
	public ScreenshotQuality get_ScreenshotQuality() { }

	[CompilerGenerated]
	public bool get_SendDefaultPii() { }

	[CompilerGenerated]
	public int get_ShutdownTimeout() { }

	[CompilerGenerated]
	public bool get_StructuredLogOnDebugLog() { }

	[CompilerGenerated]
	public bool get_StructuredLogOnDebugLogAssertion() { }

	[CompilerGenerated]
	public bool get_StructuredLogOnDebugLogError() { }

	[CompilerGenerated]
	public bool get_StructuredLogOnDebugLogException() { }

	[CompilerGenerated]
	public bool get_StructuredLogOnDebugLogWarning() { }

	[CompilerGenerated]
	public bool get_SwitchNativeSupportEnabled() { }

	[CompilerGenerated]
	public int get_ThrottleDedupeWindow() { }

	[CompilerGenerated]
	public double get_TracesSampleRate() { }

	[CompilerGenerated]
	public bool get_WindowsNativeSupportEnabled() { }

	[CompilerGenerated]
	public bool get_XboxNativeSupportEnabled() { }

	public static string GetConfigPath(string notDefaultConfigName = null) { }

	private void HandleExceptionFilter(SentryUnityOptions options) { }

	[NullableContext(2)]
	public static SentryUnityOptions LoadSentryUnityOptions() { }

	[CompilerGenerated]
	public void set_AddBreadcrumbsWithStructuredLogs(bool value) { }

	[CompilerGenerated]
	public void set_AndroidNativeSupportEnabled(bool value) { }

	[CompilerGenerated]
	public void set_AnrDetectionEnabled(bool value) { }

	[CompilerGenerated]
	public void set_AnrTimeout(int value) { }

	[CompilerGenerated]
	public void set_AppHangTimeout(int value) { }

	[CompilerGenerated]
	public void set_AttachScreenshot(bool value) { }

	[CompilerGenerated]
	public void set_AttachStacktrace(bool value) { }

	[CompilerGenerated]
	public void set_AttachViewHierarchy(bool value) { }

	[CompilerGenerated]
	public void set_AutoAwakeTraces(bool value) { }

	[CompilerGenerated]
	public void set_AutoSceneLoadTraces(bool value) { }

	[CompilerGenerated]
	public void set_AutoSessionTracking(bool value) { }

	[CompilerGenerated]
	public void set_AutoSessionTrackingInterval(int value) { }

	[CompilerGenerated]
	public void set_AutoStartupTraces(bool value) { }

	[CompilerGenerated]
	public void set_BreadcrumbsForAsserts(bool value) { }

	[CompilerGenerated]
	public void set_BreadcrumbsForErrors(bool value) { }

	[CompilerGenerated]
	public void set_BreadcrumbsForLogs(bool value) { }

	[CompilerGenerated]
	public void set_BreadcrumbsForWarnings(bool value) { }

	[CompilerGenerated]
	public void set_CaptureFailedRequests(bool value) { }

	[CompilerGenerated]
	public void set_CaptureInEditor(bool value) { }

	[CompilerGenerated]
	public void set_CaptureLogErrorEvents(bool value) { }

	[CompilerGenerated]
	public void set_DebounceTimeError(int value) { }

	[CompilerGenerated]
	public void set_DebounceTimeLog(int value) { }

	[CompilerGenerated]
	public void set_DebounceTimeWarning(int value) { }

	[CompilerGenerated]
	public void set_Debug(bool value) { }

	[CompilerGenerated]
	public void set_DebugOnlyInEditor(bool value) { }

	[CompilerGenerated]
	public void set_DiagnosticLevel(SentryLevel value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_Dsn(string value) { }

	[CompilerGenerated]
	public void set_EnableAppHangTracking(bool value) { }

	[CompilerGenerated]
	public void set_Enabled(bool value) { }

	[CompilerGenerated]
	public void set_EnableErrorEventThrottling(bool value) { }

	[CompilerGenerated]
	public void set_EnableLogDebouncing(bool value) { }

	[CompilerGenerated]
	public void set_EnableMetrics(bool value) { }

	[CompilerGenerated]
	public void set_EnableOfflineCaching(bool value) { }

	[CompilerGenerated]
	public void set_EnableStructuredLogging(bool value) { }

	[CompilerGenerated]
	public void set_EnvironmentOverride(string value) { }

	[CompilerGenerated]
	public void set_Experimental(ExperimentalSentryUnityOptions value) { }

	[CompilerGenerated]
	public void set_FailedRequestStatusCodes(List<Int32> value) { }

	[CompilerGenerated]
	public void set_FilterBadGatewayExceptions(bool value) { }

	[CompilerGenerated]
	public void set_FilterSocketExceptions(bool value) { }

	[CompilerGenerated]
	public void set_FilterWebExceptions(bool value) { }

	[CompilerGenerated]
	public void set_Il2CppLineNumberSupportEnabled(bool value) { }

	[CompilerGenerated]
	public void set_InitCacheFlushTimeout(int value) { }

	[CompilerGenerated]
	public void set_IosNativeSupportEnabled(bool value) { }

	[CompilerGenerated]
	public void set_IsEnvironmentUser(bool value) { }

	[CompilerGenerated]
	public void set_LinuxNativeSupportEnabled(bool value) { }

	[CompilerGenerated]
	public void set_MacosNativeSupportEnabled(bool value) { }

	[CompilerGenerated]
	public void set_MaxBreadcrumbs(int value) { }

	[CompilerGenerated]
	public void set_MaxCacheItems(int value) { }

	[CompilerGenerated]
	public void set_MaxQueueItems(int value) { }

	[CompilerGenerated]
	public void set_MaxViewHierarchyDepth(int value) { }

	[CompilerGenerated]
	public void set_MaxViewHierarchyObjectChildCount(int value) { }

	[CompilerGenerated]
	public void set_MaxViewHierarchyRootObjects(int value) { }

	[CompilerGenerated]
	public void set_NdkIntegrationEnabled(bool value) { }

	[CompilerGenerated]
	public void set_NdkScopeSyncEnabled(bool value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_OptionsConfiguration(SentryOptionsConfiguration value) { }

	[CompilerGenerated]
	public void set_PlayStationNativeSupportEnabled(bool value) { }

	[CompilerGenerated]
	public void set_PostGenerateGradleProjectCallbackOrder(int value) { }

	[CompilerGenerated]
	public void set_ReleaseOverride(string value) { }

	[CompilerGenerated]
	public void set_ReportAssembliesMode(ReportAssembliesMode value) { }

	[CompilerGenerated]
	public void set_SampleRate(float value) { }

	[CompilerGenerated]
	public void set_ScreenshotCompression(int value) { }

	[CompilerGenerated]
	public void set_ScreenshotQuality(ScreenshotQuality value) { }

	[CompilerGenerated]
	public void set_SendDefaultPii(bool value) { }

	[CompilerGenerated]
	public void set_ShutdownTimeout(int value) { }

	[CompilerGenerated]
	public void set_StructuredLogOnDebugLog(bool value) { }

	[CompilerGenerated]
	public void set_StructuredLogOnDebugLogAssertion(bool value) { }

	[CompilerGenerated]
	public void set_StructuredLogOnDebugLogError(bool value) { }

	[CompilerGenerated]
	public void set_StructuredLogOnDebugLogException(bool value) { }

	[CompilerGenerated]
	public void set_StructuredLogOnDebugLogWarning(bool value) { }

	[CompilerGenerated]
	public void set_SwitchNativeSupportEnabled(bool value) { }

	[CompilerGenerated]
	public void set_ThrottleDedupeWindow(int value) { }

	[CompilerGenerated]
	public void set_TracesSampleRate(double value) { }

	[CompilerGenerated]
	public void set_WindowsNativeSupportEnabled(bool value) { }

	[CompilerGenerated]
	public void set_XboxNativeSupportEnabled(bool value) { }

	internal bool ShouldDebug(bool isEditorPlayer) { }

	[NullableContext(2)]
	internal SentryUnityOptions ToSentryUnityOptions(IApplication application = null, ISentryUnityInfo unityInfo = null, bool isBuilding = false) { }

}

