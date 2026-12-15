namespace Sentry.Unity;

[Nullable(0)]
[NullableContext(1)]
public sealed class SentryUnityOptions : SentryOptions
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<Char, Boolean> <>9__242_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <.ctor>b__242_0(char c) { }

	}

	public const string PackageName = "io.sentry.unity"; //Field offset: 0x0
	[CompilerGenerated]
	private bool <Enabled>k__BackingField; //Field offset: 0x2C0
	[CompilerGenerated]
	private bool <AutoStartupTraces>k__BackingField; //Field offset: 0x2C1
	[CompilerGenerated]
	private bool <AutoSceneLoadTraces>k__BackingField; //Field offset: 0x2C2
	[CompilerGenerated]
	private bool <CaptureInEditor>k__BackingField; //Field offset: 0x2C3
	[CompilerGenerated]
	[Nullable(2)]
	private IThrottler <Throttler>k__BackingField; //Field offset: 0x2C8
	[CompilerGenerated]
	private bool <EnableLogDebouncing>k__BackingField; //Field offset: 0x2D0
	[CompilerGenerated]
	private TimeSpan <DebounceTimeLog>k__BackingField; //Field offset: 0x2D8
	[CompilerGenerated]
	private TimeSpan <DebounceTimeWarning>k__BackingField; //Field offset: 0x2E0
	[CompilerGenerated]
	private TimeSpan <DebounceTimeError>k__BackingField; //Field offset: 0x2E8
	private CompressionLevelWithAuto _requestBodyCompressionLevel; //Field offset: 0x2F0
	[CompilerGenerated]
	private bool <AttachScreenshot>k__BackingField; //Field offset: 0x2F4
	[CompilerGenerated]
	private bool <AttachViewHierarchy>k__BackingField; //Field offset: 0x2F5
	[CompilerGenerated]
	private int <MaxViewHierarchyRootObjects>k__BackingField; //Field offset: 0x2F8
	[CompilerGenerated]
	private int <MaxViewHierarchyObjectChildCount>k__BackingField; //Field offset: 0x2FC
	[CompilerGenerated]
	private int <MaxViewHierarchyDepth>k__BackingField; //Field offset: 0x300
	[CompilerGenerated]
	private ScreenshotQuality <ScreenshotQuality>k__BackingField; //Field offset: 0x304
	[CompilerGenerated]
	private int <ScreenshotCompression>k__BackingField; //Field offset: 0x308
	[CompilerGenerated]
	private Dictionary<LogType, Boolean> <CaptureStructuredLogsForLogType>k__BackingField; //Field offset: 0x310
	[CompilerGenerated]
	private bool <AddBreadcrumbsWithStructuredLogs>k__BackingField; //Field offset: 0x318
	[CompilerGenerated]
	private bool <CaptureLogErrorEvents>k__BackingField; //Field offset: 0x319
	[CompilerGenerated]
	private Dictionary<LogType, Boolean> <AddBreadcrumbsForLogType>k__BackingField; //Field offset: 0x320
	[CompilerGenerated]
	private TimeSpan <AnrTimeout>k__BackingField; //Field offset: 0x328
	[CompilerGenerated]
	private bool <FilterBadGatewayExceptions>k__BackingField; //Field offset: 0x330
	[CompilerGenerated]
	private bool <IosNativeSupportEnabled>k__BackingField; //Field offset: 0x331
	[CompilerGenerated]
	private bool <IosWatchdogTerminationIntegrationEnabled>k__BackingField; //Field offset: 0x332
	[CompilerGenerated]
	private bool <EnableAppHangTracking>k__BackingField; //Field offset: 0x333
	[CompilerGenerated]
	private TimeSpan <AppHangTimeout>k__BackingField; //Field offset: 0x338
	[CompilerGenerated]
	private NativeInitializationType <IosNativeInitializationType>k__BackingField; //Field offset: 0x340
	[CompilerGenerated]
	private bool <AndroidNativeSupportEnabled>k__BackingField; //Field offset: 0x344
	[CompilerGenerated]
	private NativeInitializationType <AndroidNativeInitializationType>k__BackingField; //Field offset: 0x348
	[CompilerGenerated]
	private bool <AndroidNativeAnrEnabled>k__BackingField; //Field offset: 0x34C
	[CompilerGenerated]
	private bool <AndroidReportHistoricalAnrs>k__BackingField; //Field offset: 0x34D
	[CompilerGenerated]
	private bool <AndroidAttachAnrThreadDump>k__BackingField; //Field offset: 0x34E
	[CompilerGenerated]
	private bool <AndroidTombstoneEnabled>k__BackingField; //Field offset: 0x34F
	[CompilerGenerated]
	private bool <AndroidReportHistoricalTombstones>k__BackingField; //Field offset: 0x350
	[CompilerGenerated]
	private bool <NdkIntegrationEnabled>k__BackingField; //Field offset: 0x351
	[CompilerGenerated]
	private bool <NdkScopeSyncEnabled>k__BackingField; //Field offset: 0x352
	[CompilerGenerated]
	private int <PostGenerateGradleProjectCallbackOrder>k__BackingField; //Field offset: 0x354
	[CompilerGenerated]
	private bool <WindowsNativeSupportEnabled>k__BackingField; //Field offset: 0x358
	[CompilerGenerated]
	private bool <MacosNativeSupportEnabled>k__BackingField; //Field offset: 0x359
	[CompilerGenerated]
	private readonly ExperimentalSentryUnityOptions <Experimental>k__BackingField; //Field offset: 0x360
	[CompilerGenerated]
	private bool <LinuxNativeSupportEnabled>k__BackingField; //Field offset: 0x368
	[CompilerGenerated]
	private bool <XboxNativeSupportEnabled>k__BackingField; //Field offset: 0x369
	[CompilerGenerated]
	private bool <PlayStationNativeSupportEnabled>k__BackingField; //Field offset: 0x36A
	[CompilerGenerated]
	private bool <SwitchNativeSupportEnabled>k__BackingField; //Field offset: 0x36B
	[CompilerGenerated]
	private bool <Il2CppLineNumberSupportEnabled>k__BackingField; //Field offset: 0x36C
	[CompilerGenerated]
	private bool <PerformanceAutoInstrumentationEnabled>k__BackingField; //Field offset: 0x36D
	[CompilerGenerated]
	private StackTraceMode <StackTraceMode>k__BackingField; //Field offset: 0x370
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private Func<SentryEvent, Boolean> <BeforeCaptureScreenshotInternal>k__BackingField; //Field offset: 0x378
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1, 2})]
	private Func<Texture2D, SentryEvent, Texture2D> <BeforeSendScreenshotInternal>k__BackingField; //Field offset: 0x380
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private Func<SentryEvent, Boolean> <BeforeCaptureViewHierarchyInternal>k__BackingField; //Field offset: 0x388
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1, 2})]
	private Func<ViewHierarchy, SentryEvent, ViewHierarchy> <BeforeSendViewHierarchyInternal>k__BackingField; //Field offset: 0x390
	[Nullable(2)]
	internal string _defaultUserId; //Field offset: 0x398
	internal bool MultiThreading; //Field offset: 0x3A0
	[CompilerGenerated]
	[Nullable(2)]
	private ContextWriter <NativeContextWriter>k__BackingField; //Field offset: 0x3A8
	[CompilerGenerated]
	[Nullable(2)]
	private INativeDebugImageProvider <NativeDebugImageProvider>k__BackingField; //Field offset: 0x3B0
	[CompilerGenerated]
	[Nullable(2)]
	private Action <NativeSupportCloseCallback>k__BackingField; //Field offset: 0x3B8
	[CompilerGenerated]
	private List<String> <SdkIntegrationNames>k__BackingField; //Field offset: 0x3C0
	[CompilerGenerated]
	private ISentryUnityInfo <UnityInfo>k__BackingField; //Field offset: 0x3C8
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private Action<SentryUnityOptions> <PlatformConfiguration>k__BackingField; //Field offset: 0x3D0

	public Dictionary<LogType, Boolean> AddBreadcrumbsForLogType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public bool AddBreadcrumbsWithStructuredLogs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool AndroidAttachAnrThreadDump
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool AndroidNativeAnrEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public NativeInitializationType AndroidNativeInitializationType
	{
		[CompilerGenerated]
		 get { } //Length: 7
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

	public bool AndroidReportHistoricalAnrs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool AndroidReportHistoricalTombstones
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool AndroidTombstoneEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public TimeSpan AnrTimeout
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public TimeSpan AppHangTimeout
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool AttachScreenshot
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool AttachViewHierarchy
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool AutoSceneLoadTraces
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool AutoStartupTraces
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	internal Func<SentryEvent, Boolean> BeforeCaptureScreenshotInternal
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	internal Func<SentryEvent, Boolean> BeforeCaptureViewHierarchyInternal
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1, 2})]
	internal Func<Texture2D, SentryEvent, Texture2D> BeforeSendScreenshotInternal
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1, 2})]
	internal Func<ViewHierarchy, SentryEvent, ViewHierarchy> BeforeSendViewHierarchyInternal
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public bool CaptureInEditor
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool CaptureLogErrorEvents
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public Dictionary<LogType, Boolean> CaptureStructuredLogsForLogType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	[Obsolete("Use Throttler instead. This property will be removed in a future version.")]
	public TimeSpan DebounceTimeError
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[Obsolete("Use Throttler instead. This property will be removed in a future version.")]
	public TimeSpan DebounceTimeLog
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[Obsolete("Use Throttler instead. This property will be removed in a future version.")]
	public TimeSpan DebounceTimeWarning
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[Nullable(2)]
	internal string DefaultUserId
	{
		[NullableContext(2)]
		internal get { } //Length: 8
		[NullableContext(2)]
		internal set { } //Length: 164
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
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	[Obsolete("Use Throttler instead. This property will be removed in a future version.")]
	public bool EnableLogDebouncing
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public ExperimentalSentryUnityOptions Experimental
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool FilterBadGatewayExceptions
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

	public NativeInitializationType IosNativeInitializationType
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

	public bool IosWatchdogTerminationIntegrationEnabled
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

	public int MaxViewHierarchyDepth
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public int MaxViewHierarchyObjectChildCount
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public int MaxViewHierarchyRootObjects
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	[Nullable(2)]
	internal ContextWriter NativeContextWriter
	{
		[CompilerGenerated]
		[NullableContext(2)]
		internal get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		internal set { } //Length: 19
	}

	[Nullable(2)]
	internal INativeDebugImageProvider NativeDebugImageProvider
	{
		[CompilerGenerated]
		[NullableContext(2)]
		internal get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		internal set { } //Length: 19
	}

	[Nullable(2)]
	internal Action NativeSupportCloseCallback
	{
		[CompilerGenerated]
		[NullableContext(2)]
		internal get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		internal set { } //Length: 19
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

	public bool PerformanceAutoInstrumentationEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	internal Action<SentryUnityOptions> PlatformConfiguration
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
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

	public CompressionLevelWithAuto RequestBodyCompressionLevel
	{
		 get { } //Length: 7
		 set { } //Length: 24
	}

	public int ScreenshotCompression
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public ScreenshotQuality ScreenshotQuality
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	internal List<String> SdkIntegrationNames
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 19
	}

	public private StackTraceMode StackTraceMode
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public bool SwitchNativeSupportEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	[Nullable(2)]
	public IThrottler Throttler
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 19
	}

	internal ISentryUnityInfo UnityInfo
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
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

	[NullableContext(2)]
	internal SentryUnityOptions(IApplication application = null, SentryMonoBehaviour behaviour = null, ISentryUnityInfo unityInfo = null, bool isBuilding = false) { }

	public SentryUnityOptions() { }

	[CompilerGenerated]
	public Dictionary<LogType, Boolean> get_AddBreadcrumbsForLogType() { }

	[CompilerGenerated]
	public bool get_AddBreadcrumbsWithStructuredLogs() { }

	[CompilerGenerated]
	public bool get_AndroidAttachAnrThreadDump() { }

	[CompilerGenerated]
	public bool get_AndroidNativeAnrEnabled() { }

	[CompilerGenerated]
	public NativeInitializationType get_AndroidNativeInitializationType() { }

	[CompilerGenerated]
	public bool get_AndroidNativeSupportEnabled() { }

	[CompilerGenerated]
	public bool get_AndroidReportHistoricalAnrs() { }

	[CompilerGenerated]
	public bool get_AndroidReportHistoricalTombstones() { }

	[CompilerGenerated]
	public bool get_AndroidTombstoneEnabled() { }

	[CompilerGenerated]
	public TimeSpan get_AnrTimeout() { }

	[CompilerGenerated]
	public TimeSpan get_AppHangTimeout() { }

	[CompilerGenerated]
	public bool get_AttachScreenshot() { }

	[CompilerGenerated]
	public bool get_AttachViewHierarchy() { }

	[CompilerGenerated]
	public bool get_AutoSceneLoadTraces() { }

	[CompilerGenerated]
	public bool get_AutoStartupTraces() { }

	[CompilerGenerated]
	internal Func<SentryEvent, Boolean> get_BeforeCaptureScreenshotInternal() { }

	[CompilerGenerated]
	internal Func<SentryEvent, Boolean> get_BeforeCaptureViewHierarchyInternal() { }

	[CompilerGenerated]
	internal Func<Texture2D, SentryEvent, Texture2D> get_BeforeSendScreenshotInternal() { }

	[CompilerGenerated]
	internal Func<ViewHierarchy, SentryEvent, ViewHierarchy> get_BeforeSendViewHierarchyInternal() { }

	[CompilerGenerated]
	public bool get_CaptureInEditor() { }

	[CompilerGenerated]
	public bool get_CaptureLogErrorEvents() { }

	[CompilerGenerated]
	public Dictionary<LogType, Boolean> get_CaptureStructuredLogsForLogType() { }

	[CompilerGenerated]
	public TimeSpan get_DebounceTimeError() { }

	[CompilerGenerated]
	public TimeSpan get_DebounceTimeLog() { }

	[CompilerGenerated]
	public TimeSpan get_DebounceTimeWarning() { }

	[NullableContext(2)]
	internal string get_DefaultUserId() { }

	[CompilerGenerated]
	public bool get_EnableAppHangTracking() { }

	[CompilerGenerated]
	public bool get_Enabled() { }

	[CompilerGenerated]
	public bool get_EnableLogDebouncing() { }

	[CompilerGenerated]
	public ExperimentalSentryUnityOptions get_Experimental() { }

	[CompilerGenerated]
	public bool get_FilterBadGatewayExceptions() { }

	[CompilerGenerated]
	public bool get_Il2CppLineNumberSupportEnabled() { }

	[CompilerGenerated]
	public NativeInitializationType get_IosNativeInitializationType() { }

	[CompilerGenerated]
	public bool get_IosNativeSupportEnabled() { }

	[CompilerGenerated]
	public bool get_IosWatchdogTerminationIntegrationEnabled() { }

	[CompilerGenerated]
	public bool get_LinuxNativeSupportEnabled() { }

	[CompilerGenerated]
	public bool get_MacosNativeSupportEnabled() { }

	[CompilerGenerated]
	public int get_MaxViewHierarchyDepth() { }

	[CompilerGenerated]
	public int get_MaxViewHierarchyObjectChildCount() { }

	[CompilerGenerated]
	public int get_MaxViewHierarchyRootObjects() { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal ContextWriter get_NativeContextWriter() { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal INativeDebugImageProvider get_NativeDebugImageProvider() { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal Action get_NativeSupportCloseCallback() { }

	[CompilerGenerated]
	public bool get_NdkIntegrationEnabled() { }

	[CompilerGenerated]
	public bool get_NdkScopeSyncEnabled() { }

	[CompilerGenerated]
	public bool get_PerformanceAutoInstrumentationEnabled() { }

	[CompilerGenerated]
	internal Action<SentryUnityOptions> get_PlatformConfiguration() { }

	[CompilerGenerated]
	public bool get_PlayStationNativeSupportEnabled() { }

	[CompilerGenerated]
	public int get_PostGenerateGradleProjectCallbackOrder() { }

	public CompressionLevelWithAuto get_RequestBodyCompressionLevel() { }

	[CompilerGenerated]
	public int get_ScreenshotCompression() { }

	[CompilerGenerated]
	public ScreenshotQuality get_ScreenshotQuality() { }

	[CompilerGenerated]
	internal List<String> get_SdkIntegrationNames() { }

	[CompilerGenerated]
	public StackTraceMode get_StackTraceMode() { }

	[CompilerGenerated]
	public bool get_SwitchNativeSupportEnabled() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public IThrottler get_Throttler() { }

	[CompilerGenerated]
	internal ISentryUnityInfo get_UnityInfo() { }

	[CompilerGenerated]
	public bool get_WindowsNativeSupportEnabled() { }

	[CompilerGenerated]
	public bool get_XboxNativeSupportEnabled() { }

	internal static bool IsKnownPlatform(Nullable<RuntimePlatform> platform = null) { }

	[CompilerGenerated]
	public void set_AddBreadcrumbsForLogType(Dictionary<LogType, Boolean> value) { }

	[CompilerGenerated]
	public void set_AddBreadcrumbsWithStructuredLogs(bool value) { }

	[CompilerGenerated]
	public void set_AndroidAttachAnrThreadDump(bool value) { }

	[CompilerGenerated]
	public void set_AndroidNativeAnrEnabled(bool value) { }

	[CompilerGenerated]
	public void set_AndroidNativeInitializationType(NativeInitializationType value) { }

	[CompilerGenerated]
	public void set_AndroidNativeSupportEnabled(bool value) { }

	[CompilerGenerated]
	public void set_AndroidReportHistoricalAnrs(bool value) { }

	[CompilerGenerated]
	public void set_AndroidReportHistoricalTombstones(bool value) { }

	[CompilerGenerated]
	public void set_AndroidTombstoneEnabled(bool value) { }

	[CompilerGenerated]
	public void set_AnrTimeout(TimeSpan value) { }

	[CompilerGenerated]
	public void set_AppHangTimeout(TimeSpan value) { }

	[CompilerGenerated]
	public void set_AttachScreenshot(bool value) { }

	[CompilerGenerated]
	public void set_AttachViewHierarchy(bool value) { }

	[CompilerGenerated]
	public void set_AutoSceneLoadTraces(bool value) { }

	[CompilerGenerated]
	public void set_AutoStartupTraces(bool value) { }

	[CompilerGenerated]
	private void set_BeforeCaptureScreenshotInternal(Func<SentryEvent, Boolean> value) { }

	[CompilerGenerated]
	private void set_BeforeCaptureViewHierarchyInternal(Func<SentryEvent, Boolean> value) { }

	[CompilerGenerated]
	private void set_BeforeSendScreenshotInternal(Func<Texture2D, SentryEvent, Texture2D> value) { }

	[CompilerGenerated]
	private void set_BeforeSendViewHierarchyInternal(Func<ViewHierarchy, SentryEvent, ViewHierarchy> value) { }

	[CompilerGenerated]
	public void set_CaptureInEditor(bool value) { }

	[CompilerGenerated]
	public void set_CaptureLogErrorEvents(bool value) { }

	[CompilerGenerated]
	public void set_CaptureStructuredLogsForLogType(Dictionary<LogType, Boolean> value) { }

	[CompilerGenerated]
	public void set_DebounceTimeError(TimeSpan value) { }

	[CompilerGenerated]
	public void set_DebounceTimeLog(TimeSpan value) { }

	[CompilerGenerated]
	public void set_DebounceTimeWarning(TimeSpan value) { }

	[NullableContext(2)]
	internal void set_DefaultUserId(string value) { }

	[CompilerGenerated]
	public void set_EnableAppHangTracking(bool value) { }

	[CompilerGenerated]
	public void set_Enabled(bool value) { }

	[CompilerGenerated]
	public void set_EnableLogDebouncing(bool value) { }

	[CompilerGenerated]
	public void set_FilterBadGatewayExceptions(bool value) { }

	[CompilerGenerated]
	public void set_Il2CppLineNumberSupportEnabled(bool value) { }

	[CompilerGenerated]
	public void set_IosNativeInitializationType(NativeInitializationType value) { }

	[CompilerGenerated]
	public void set_IosNativeSupportEnabled(bool value) { }

	[CompilerGenerated]
	public void set_IosWatchdogTerminationIntegrationEnabled(bool value) { }

	[CompilerGenerated]
	public void set_LinuxNativeSupportEnabled(bool value) { }

	[CompilerGenerated]
	public void set_MacosNativeSupportEnabled(bool value) { }

	[CompilerGenerated]
	public void set_MaxViewHierarchyDepth(int value) { }

	[CompilerGenerated]
	public void set_MaxViewHierarchyObjectChildCount(int value) { }

	[CompilerGenerated]
	public void set_MaxViewHierarchyRootObjects(int value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal void set_NativeContextWriter(ContextWriter value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal void set_NativeDebugImageProvider(INativeDebugImageProvider value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal void set_NativeSupportCloseCallback(Action value) { }

	[CompilerGenerated]
	public void set_NdkIntegrationEnabled(bool value) { }

	[CompilerGenerated]
	public void set_NdkScopeSyncEnabled(bool value) { }

	[CompilerGenerated]
	public void set_PerformanceAutoInstrumentationEnabled(bool value) { }

	[CompilerGenerated]
	private void set_PlatformConfiguration(Action<SentryUnityOptions> value) { }

	[CompilerGenerated]
	public void set_PlayStationNativeSupportEnabled(bool value) { }

	[CompilerGenerated]
	public void set_PostGenerateGradleProjectCallbackOrder(int value) { }

	public void set_RequestBodyCompressionLevel(CompressionLevelWithAuto value) { }

	[CompilerGenerated]
	public void set_ScreenshotCompression(int value) { }

	[CompilerGenerated]
	public void set_ScreenshotQuality(ScreenshotQuality value) { }

	[CompilerGenerated]
	internal void set_SdkIntegrationNames(List<String> value) { }

	[CompilerGenerated]
	private void set_StackTraceMode(StackTraceMode value) { }

	[CompilerGenerated]
	public void set_SwitchNativeSupportEnabled(bool value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_Throttler(IThrottler value) { }

	[CompilerGenerated]
	private void set_UnityInfo(ISentryUnityInfo value) { }

	[CompilerGenerated]
	public void set_WindowsNativeSupportEnabled(bool value) { }

	[CompilerGenerated]
	public void set_XboxNativeSupportEnabled(bool value) { }

	public void SetBeforeCaptureScreenshot(Func<SentryEvent, Boolean> beforeAttachScreenshot) { }

	public void SetBeforeCaptureViewHierarchy(Func<SentryEvent, Boolean> beforeAttachViewHierarchy) { }

	public void SetBeforeSendScreenshot(Func<Texture2D, SentryEvent, Texture2D> beforeSendScreenshot) { }

	public void SetBeforeSendViewHierarchy(Func<ViewHierarchy, SentryEvent, ViewHierarchy> beforeSendViewHierarchy) { }

	public virtual string ToString() { }

}

