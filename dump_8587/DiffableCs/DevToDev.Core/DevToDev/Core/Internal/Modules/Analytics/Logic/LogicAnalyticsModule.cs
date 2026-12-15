namespace DevToDev.Core.Internal.Modules.Analytics.Logic;

internal class LogicAnalyticsModule : ILogicAnalyticsModule, IAnalyticsModule, IReleasable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<CurrencyAccrualsEntity, Boolean> <>9__89_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <TryGenerateCurrencyAccrualsEventForInactiveUsers>b__89_0(CurrencyAccrualsEntity x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass40_0
	{
		public Action<Int64> listener; //Field offset: 0x10
		public LogicAnalyticsModule <>4__this; //Field offset: 0x18

		public <>c__DisplayClass40_0() { }

		internal void <SetIdentifiersListener>b__0(long devtodevId) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass41_0
	{
		public Action callback; //Field offset: 0x10
		public LogicAnalyticsModule <>4__this; //Field offset: 0x18

		public <>c__DisplayClass41_0() { }

		internal void <SetInitializationCompleteCallback>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass42_0
	{
		public Action<Boolean> listener; //Field offset: 0x10
		public LogicAnalyticsModule <>4__this; //Field offset: 0x18

		public <>c__DisplayClass42_0() { }

		internal void <SetUserCountingListener>b__0(bool userCounting) { }

	}

	[CompilerGenerated]
	private struct <ApplicationActivateEventHandler>d__94 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public LogicAnalyticsModule <>4__this; //Field offset: 0x20
		private TaskAwaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ApplicationDeactivateEventHandler>d__95 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public LogicAnalyticsModule <>4__this; //Field offset: 0x20
		private TaskAwaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ApplyAnalyticsConfigurationParameters>d__81 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public string userId; //Field offset: 0x20
		public LogicAnalyticsModule <>4__this; //Field offset: 0x28
		public Nullable<Int32> currentLevel; //Field offset: 0x30
		public Nullable<Boolean> trackingAvailable; //Field offset: 0x38
		public string applicationVersion; //Field offset: 0x40
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Initialize>d__57 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public string appKey; //Field offset: 0x20
		public LogicAnalyticsModule <>4__this; //Field offset: 0x28
		public string platformKey; //Field offset: 0x30
		public ELogLevel logLevel; //Field offset: 0x38
		public string userId; //Field offset: 0x40
		public Nullable<Int32> currentLevel; //Field offset: 0x48
		public string applicationVersion; //Field offset: 0x50
		public Nullable<Boolean> trackingAvailable; //Field offset: 0x58
		private TaskAwaiter <>u__1; //Field offset: 0x60
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x68

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <LevelUp>d__68 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public LogicAnalyticsModule <>4__this; //Field offset: 0x20
		public int level; //Field offset: 0x28
		public IReadOnlyDictionary<String, Int64> balance; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ReplaceUserId>d__49 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public LogicAnalyticsModule <>4__this; //Field offset: 0x20
		public string fromUserId; //Field offset: 0x28
		public string toUserId; //Field offset: 0x30
		private string <activeUser>5__2; //Field offset: 0x38
		private TaskAwaiter <>u__1; //Field offset: 0x40
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SafeInvokeSessionStartEvent>d__91 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public LogicAnalyticsModule <>4__this; //Field offset: 0x20
		private TaskAwaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SetCurrentLevel>d__53 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public LogicAnalyticsModule <>4__this; //Field offset: 0x20
		public int level; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SetTrackingAvailability>d__55 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public LogicAnalyticsModule <>4__this; //Field offset: 0x20
		public bool value; //Field offset: 0x28
		private string <inProgress>5__2; //Field offset: 0x30
		private TaskAwaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SetUserId>d__48 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public LogicAnalyticsModule <>4__this; //Field offset: 0x20
		public string userId; //Field offset: 0x28
		private string <deviceId>5__2; //Field offset: 0x30
		private TaskAwaiter <>u__1; //Field offset: 0x38
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <StartActivity>d__59 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public LogicAnalyticsModule <>4__this; //Field offset: 0x20
		private TaskAwaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <StartSdk>d__83 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public LogicAnalyticsModule <>4__this; //Field offset: 0x20
		private TaskAwaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <TryGenerateDeviceInfoEvent>d__90 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public LogicAnalyticsModule <>4__this; //Field offset: 0x20
		private string <inProgress>5__2; //Field offset: 0x28
		private DeviceInfo <deviceInfo>5__3; //Field offset: 0x30
		private TaskAwaiter<DisplayInfo> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <TryStartSdk>d__82 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public LogicAnalyticsModule <>4__this; //Field offset: 0x20
		private TaskAwaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <VirtualCurrencyPayment>d__64 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public LogicAnalyticsModule <>4__this; //Field offset: 0x20
		public string purchaseCurrency; //Field offset: 0x28
		public int purchasePrice; //Field offset: 0x30
		public string purchaseId; //Field offset: 0x38
		public string purchaseType; //Field offset: 0x40
		public int purchaseAmount; //Field offset: 0x48
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private IActivityService activityService; //Field offset: 0x10
	private IApplicationService applicationService; //Field offset: 0x18
	private IConfigService configService; //Field offset: 0x20
	private ICurrencyAccrualService currencyAccrualService; //Field offset: 0x28
	private IEventService eventService; //Field offset: 0x30
	private IReportService reportService; //Field offset: 0x38
	private ILevelResourceService levelResourceService; //Field offset: 0x40
	private IDeviceService deviceService; //Field offset: 0x48
	private IProjectService projectService; //Field offset: 0x50
	private ITimerService timerService; //Field offset: 0x58
	private IUserService userService; //Field offset: 0x60
	private IPeopleService peopleService; //Field offset: 0x68
	private readonly IStateService stateService; //Field offset: 0x70
	private IStateManager stateManager; //Field offset: 0x78
	private IStorage storage; //Field offset: 0x80
	private ISdkMigration sdkMigration; //Field offset: 0x88
	private IRemoteConfigStorage remoteConfigStorage; //Field offset: 0x90
	private IABTestsModule abTestsModule; //Field offset: 0x98
	private bool started; //Field offset: 0xA0
	private Action<Int64> onIdentifiersUpdate; //Field offset: 0xA8
	private Action onInitializationComplete; //Field offset: 0xB0
	private Action<Boolean> onUserCountingTypeChanged; //Field offset: 0xB8
	[CompilerGenerated]
	private Func<Task> OnSessionActivated; //Field offset: 0xC0
	[CompilerGenerated]
	private bool <IsInitialized>k__BackingField; //Field offset: 0xC8

	public override event Func<Task> OnSessionActivated
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	public private override bool IsInitialized
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public override bool IsSessionActive
	{
		 get { } //Length: 70
	}

	public override bool IsTrackingAvailable
	{
		 get { } //Length: 73
	}

	public LogicAnalyticsModule(IActivityService activityService, IApplicationService applicationService, IConfigService configService, ICurrencyAccrualService currencyAccrualService, IEventService eventService, IReportService reportService, ILevelResourceService levelResourceService, IDeviceService deviceService, IProjectService projectService, ITimerService timerService, IUserService userService, IPeopleService peopleService, IStateService stateService, IStateManager stateManager, IStorage storage, ISdkMigration sdkMigration, IRemoteConfigStorage remoteConfigStorage, IABTestsModule abTestsModule) { }

	private Task ActivityTimerTickEventHandler() { }

	[CompilerGenerated]
	public override void add_OnSessionActivated(Func<Task> value) { }

	public override Task AdImpression(string network, double revenue, string placement, string unit) { }

	private Task AliveTimerTickEventHandler() { }

	[AsyncStateMachine(typeof(<ApplicationActivateEventHandler>d__94))]
	private Task ApplicationActivateEventHandler() { }

	[AsyncStateMachine(typeof(<ApplicationDeactivateEventHandler>d__95))]
	private Task ApplicationDeactivateEventHandler() { }

	[AsyncStateMachine(typeof(<ApplyAnalyticsConfigurationParameters>d__81))]
	private Task ApplyAnalyticsConfigurationParameters(Nullable<Int32> currentLevel, string userId, string applicationVersion, Nullable<Boolean> trackingAvailable) { }

	private void AssertActivity(bool active) { }

	private void AssertInitialization(bool initialized) { }

	private void AssertTracking(bool available) { }

	public override void Cheater(bool cheater) { }

	public override Task CoppaControlEnable() { }

	public override Task CurrencyAccrual(EAccrualType type, string source, string name, int amount) { }

	private Task CurrencyAccrualTimerTickEventHandler() { }

	public override Task CurrentBalance(IReadOnlyDictionary<String, Int64> balance) { }

	public override Task CustomEvent(string eventName, IReadOnlyDictionary<String, Object> parameters) { }

	private void DeinitializeEventHandlers() { }

	public override Task FinishProgressionEvent(string eventName, bool successfulCompletion, int duration, IReadOnlyDictionary<String, Int64> spent, IReadOnlyDictionary<String, Int64> earned) { }

	private void FullStackEventHandler() { }

	[CompilerGenerated]
	public override bool get_IsInitialized() { }

	public override bool get_IsSessionActive() { }

	public override bool get_IsTrackingAvailable() { }

	public override string GetActiveUserIdInternal() { }

	public override Task<String> GetApplicationVersion() { }

	public override bool GetCountingFlagInternal() { }

	public override Task<Int32> GetCurrentLevel() { }

	public override Task<String> GetDeviceId() { }

	public override ExcludeEvents GetExcludeEvents() { }

	private string GetInProgress() { }

	public override string GetSdkFolderPath() { }

	public override string GetSdkVersion() { }

	public override Task<Boolean> GetTrackingAvailability() { }

	public override Task<String> GetUserId() { }

	public override IDictionary<String, Int32> GetUsersDataInternal() { }

	private Task IdentifiersUpdateEventHandler() { }

	[AsyncStateMachine(typeof(<Initialize>d__57))]
	public override Task Initialize(string appKey, string platformKey, ELogLevel logLevel, Nullable<Int32> currentLevel, string userId, string applicationVersion, Nullable<Boolean> trackingAvailable) { }

	private void InitializeEventHandler() { }

	[AsyncStateMachine(typeof(<LevelUp>d__68))]
	public override Task LevelUp(int level, IReadOnlyDictionary<String, Int64> balance) { }

	private Task OnPeopleServiceFilledCustomParams() { }

	private void PrepareRemoteConfigStorageForUserChange(string userId) { }

	public override Task PushOpened(long pushId, string buttonId) { }

	public override Task PushReceived(long pushId) { }

	public override Task PushToken(bool isAllowed, string token) { }

	public override Task RealCurrencyPayment(string orderId, double price, string productId, string currencyCode) { }

	public override Task Referrer(IReadOnlyDictionary<EReferralProperty, String> utmData) { }

	public override void Release() { }

	[CompilerGenerated]
	public override void remove_OnSessionActivated(Func<Task> value) { }

	private void RemoveTrackingRestrictedData() { }

	private void RemoveUserResources() { }

	private void RenameActiveRemoteConfig() { }

	[AsyncStateMachine(typeof(<ReplaceUserId>d__49))]
	public override Task ReplaceUserId(string fromUserId, string toUserId) { }

	private Task ReportSendEventHandler(bool isReportOfActiveUser) { }

	private Task RequestTimerTickEventHandler() { }

	[AsyncStateMachine(typeof(<SafeInvokeSessionStartEvent>d__91))]
	private Task SafeInvokeSessionStartEvent() { }

	private Task SdkConfigUpdateEventHandler() { }

	public override Task SendBufferedEvents() { }

	[CompilerGenerated]
	private void set_IsInitialized(bool value) { }

	public override Task SetApplicationVersion(string applicationVersion) { }

	[AsyncStateMachine(typeof(<SetCurrentLevel>d__53))]
	public override Task SetCurrentLevel(int level) { }

	public override Task SetIdentifiersListener(Action<Int64> listener) { }

	public override Task SetInitializationCompleteCallback(Action callback) { }

	[AsyncStateMachine(typeof(<SetTrackingAvailability>d__55))]
	public override Task SetTrackingAvailability(bool value) { }

	public override Task SetUserCountingListener(Action<Boolean> listener) { }

	[AsyncStateMachine(typeof(<SetUserId>d__48))]
	public override Task SetUserId(string userId) { }

	public override Task SocialNetworkConnect(string socialNetwork) { }

	public override Task SocialNetworkPost(string socialNetwork, string postReason) { }

	[AsyncStateMachine(typeof(<StartActivity>d__59))]
	public override Task StartActivity() { }

	public override Task StartProgressionEvent(string eventName, Nullable<Int32> difficulty, string source) { }

	[AsyncStateMachine(typeof(<StartSdk>d__83))]
	private Task StartSdk() { }

	public override Task StopActivity() { }

	public override void Tester(bool tester) { }

	private void TryGenerateCurrencyAccrualsEvent() { }

	private void TryGenerateCurrencyAccrualsEventForInactiveUsers() { }

	[AsyncStateMachine(typeof(<TryGenerateDeviceInfoEvent>d__90))]
	private Task TryGenerateDeviceInfoEvent() { }

	public override void TryGeneratePeopleEvent(bool needFullCard) { }

	[AsyncStateMachine(typeof(<TryStartSdk>d__82))]
	private Task TryStartSdk() { }

	public override Task Tutorial(int step) { }

	private Task UserCountingTypeChangeEventHandler() { }

	public override Task VirtualCurrencyPayment(string purchaseId, string purchaseType, int purchaseAmount, IReadOnlyDictionary<String, Int32> purchasePrice) { }

	[AsyncStateMachine(typeof(<VirtualCurrencyPayment>d__64))]
	public override Task VirtualCurrencyPayment(string purchaseId, string purchaseType, int purchaseAmount, int purchasePrice, string purchaseCurrency) { }

}

