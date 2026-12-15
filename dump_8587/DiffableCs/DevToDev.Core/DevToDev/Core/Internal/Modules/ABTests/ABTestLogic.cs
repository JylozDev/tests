namespace DevToDev.Core.Internal.Modules.ABTests;

internal class ABTestLogic : IABTestsModule
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair`2<String, RemoteConfigValue>, String> <>9__71_0; //Field offset: 0x8
		public static Func<KeyValuePair`2<String, RemoteConfigValue>, ERemoteConfigSource> <>9__71_1; //Field offset: 0x10
		public static Func<ABTestsExperimentJson, Boolean> <>9__86_0; //Field offset: 0x18
		public static Func<ABTestsSuitableExperiment, Int64> <>9__91_0; //Field offset: 0x20
		public static Func<ABTestsSuitableExperiment, Int64> <>9__91_1; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		internal bool <ConfigService_OnConfigUpdate>b__86_0(ABTestsExperimentJson x) { }

		internal long <ConfigService_OnOfferUpdate>b__91_0(ABTestsSuitableExperiment x) { }

		internal long <ConfigService_OnOfferUpdate>b__91_1(ABTestsSuitableExperiment x) { }

		internal string <UpdateConfig>b__71_0(KeyValuePair<String, RemoteConfigValue> x) { }

		internal ERemoteConfigSource <UpdateConfig>b__71_1(KeyValuePair<String, RemoteConfigValue> x) { }

	}

	[CompilerGenerated]
	private struct <ApplyConfig>d__65 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public ABTestLogic <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ChangeUser>d__85 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public ABTestLogic <>4__this; //Field offset: 0x20
		public UserEntry previousUser; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ConfigActualization>d__70 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public ABTestLogic <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ConfigService_OnConfigUpdate>d__86 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public ABTestLogic <>4__this; //Field offset: 0x20
		public RemoteConfigJson config; //Field offset: 0x28
		private TaskAwaiter <>u__1; //Field offset: 0x30
		private ConfiguredTaskAwaiter<Boolean> <>u__2; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <InitModule>d__66 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public ABTestLogic <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <InvalidateActiveConfig>d__69 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public ABTestLogic <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <PeopleService_OnUserCardChange>d__93 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public ABTestLogic <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ResetActiveConfigData>d__68 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public ABTestLogic <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ResetConfig>d__67 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public ABTestLogic <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <TrySearchLocalExperiment>d__77 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		public ABTestLogic <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UpdateAudienceState>d__83 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public ABTestLogic <>4__this; //Field offset: 0x20
		public UserDataJson userData; //Field offset: 0x28
		private DeviceInfo <deviceInfo>5__2; //Field offset: 0x30
		private int <userLevel>5__3; //Field offset: 0x38
		private PeopleEventEntity <peopleEvent>5__4; //Field offset: 0x40
		private ConfiguredTaskAwaiter<DisplayInfo> <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UserService_OnLevelChanged>d__94 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public ABTestLogic <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UserService_OnUserChanged>d__95 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public ABTestLogic <>4__this; //Field offset: 0x20
		public UserEntry previousUser; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IActivityService activityService; //Field offset: 0x10
	private readonly IApplicationService applicationService; //Field offset: 0x18
	private readonly IBounder bounder; //Field offset: 0x20
	private readonly IConfigService configService; //Field offset: 0x28
	private readonly IDeviceService deviceService; //Field offset: 0x30
	private readonly IEventsController eventsController; //Field offset: 0x38
	private readonly IInvolvedExperimentsService involvedExperimentsService; //Field offset: 0x40
	private readonly IPeopleService peopleService; //Field offset: 0x48
	private readonly IProjectService projectService; //Field offset: 0x50
	private readonly IRemoteConfigService remoteConfigService; //Field offset: 0x58
	private readonly IReportService reportService; //Field offset: 0x60
	private readonly IStateService stateService; //Field offset: 0x68
	private readonly ITaskQueue mainTaskQueue; //Field offset: 0x70
	private readonly ISuitableExperimentsService suitableExperimentsService; //Field offset: 0x78
	private readonly IABTestsTasksService abTestsTasksService; //Field offset: 0x80
	private readonly IUserConfigService userConfigService; //Field offset: 0x88
	private readonly IUserService userService; //Field offset: 0x90
	private readonly IValidator validator; //Field offset: 0x98
	private bool needCache; //Field offset: 0xA0
	private bool isABLogicStopped; //Field offset: 0xA1
	private bool isApplicationForeground; //Field offset: 0xA2
	[CompilerGenerated]
	private bool <ToInit>k__BackingField; //Field offset: 0xA3
	[CompilerGenerated]
	private Action<ERemoteConfigReceiveResult> <OnRemoteConfigReceive>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private Action<ERemoteConfigChangeResult, Error> <OnRemoteConfigChange>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private Action <OnRemoteConfigPrepare>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private Action<IDictionary`2<String, ERemoteConfigSource>> <OnRemoteConfigUpdate>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private Action <OnRemoteConfigDeleteExperiment>k__BackingField; //Field offset: 0xC8

	public override IDictionary<String, Object> DefaultParams
	{
		 get { } //Length: 76
		 set { } //Length: 91
	}

	public override double GroupDefinitionWaiting
	{
		 get { } //Length: 110
		 set { } //Length: 648
	}

	public override bool IsCacheTestExperimentRequested
	{
		 get { } //Length: 145
	}

	public override bool IsTestExperimentActive
	{
		 get { } //Length: 7
	}

	public override Action<ERemoteConfigChangeResult, Error> OnRemoteConfigChange
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public override Action OnRemoteConfigDeleteExperiment
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public override Action OnRemoteConfigPrepare
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public override Action<ERemoteConfigReceiveResult> OnRemoteConfigReceive
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public override Action<IDictionary`2<String, ERemoteConfigSource>> OnRemoteConfigUpdate
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public override double RemoteConfigWaiting
	{
		 get { } //Length: 107
		 set { } //Length: 645
	}

	public override IDictionary<String, Object> RemoteParams
	{
		 get { } //Length: 76
	}

	public override bool ToInit
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public ABTestLogic(IEventsController eventsController, IApplicationService applicationService, IConfigService configService, IRemoteConfigService remoteConfigService, IInvolvedExperimentsService involvedExperimentsService, ISuitableExperimentsService suitableExperimentsService, IUserConfigService userConfigService, IABTestsTasksService abTestsTasksService, IActivityService activityService, IUserService userService, IProjectService projectService, IReportService reportService, IDeviceService deviceService, IPeopleService peopleService, IStateService stateService, ITaskQueue mainTaskQueue, IValidator validator, IBounder bounder) { }

	[CompilerGenerated]
	private void <ApplicationService_OnApplicationActivate>b__97_0() { }

	[CompilerGenerated]
	private void <ApplicationService_OnApplicationDeactivate>b__98_0() { }

	[CompilerGenerated]
	private Task <ApplyConfig>b__65_0() { }

	[CompilerGenerated]
	private void <ConfigActualization>b__70_0() { }

	[CompilerGenerated]
	private Task <InvalidateActiveConfig>b__69_0() { }

	[CompilerGenerated]
	private void <ProcessFoundExperiments>b__75_0() { }

	[CompilerGenerated]
	private Task <ResetActiveConfigData>b__68_0() { }

	[CompilerGenerated]
	private Task <ResetConfig>b__67_0() { }

	[CompilerGenerated]
	private void <TryActivateExperiment>b__81_0() { }

	private Task ApplicationService_OnApplicationActivate() { }

	private Task ApplicationService_OnApplicationDeactivate() { }

	[AsyncStateMachine(typeof(<ApplyConfig>d__65))]
	public override Task ApplyConfig() { }

	public override void CacheTestExperiment() { }

	[AsyncStateMachine(typeof(<ChangeUser>d__85))]
	private Task ChangeUser(UserEntry previousUser) { }

	public override void ClearUpdatedKeys() { }

	[AsyncStateMachine(typeof(<ConfigActualization>d__70))]
	private Task ConfigActualization() { }

	private void ConfigReceivedNotification(bool isEmpty) { }

	[AsyncStateMachine(typeof(<ConfigService_OnConfigUpdate>d__86))]
	private Task ConfigService_OnConfigUpdate(RemoteConfigJson config) { }

	private Task ConfigService_OnOfferNoConnection() { }

	private Task ConfigService_OnOfferUpdate(ABTestsInvolvedExperimentsJson involvedExperiments, ABTestsSuitableExperiment[] sutableExperiments) { }

	private Task ConfigService_OnOfferUserChanged(Error error) { }

	private IDictionary<String, ERemoteConfigSource> ConvertDiffToUpdatedKeys(RemoteConfigDiff diff) { }

	public override IDictionary<String, Object> get_DefaultParams() { }

	public override double get_GroupDefinitionWaiting() { }

	public override bool get_IsCacheTestExperimentRequested() { }

	public override bool get_IsTestExperimentActive() { }

	[CompilerGenerated]
	public override Action<ERemoteConfigChangeResult, Error> get_OnRemoteConfigChange() { }

	[CompilerGenerated]
	public override Action get_OnRemoteConfigDeleteExperiment() { }

	[CompilerGenerated]
	public override Action get_OnRemoteConfigPrepare() { }

	[CompilerGenerated]
	public override Action<ERemoteConfigReceiveResult> get_OnRemoteConfigReceive() { }

	[CompilerGenerated]
	public override Action<IDictionary`2<String, ERemoteConfigSource>> get_OnRemoteConfigUpdate() { }

	public override double get_RemoteConfigWaiting() { }

	public override IDictionary<String, Object> get_RemoteParams() { }

	[CompilerGenerated]
	public override bool get_ToInit() { }

	public override IDictionary<String, ERemoteConfigSource> GetChangedConfigParams() { }

	public override IDictionary<String, RemoteConfigValue> GetConfig() { }

	public override IDictionary<String, RemoteConfigValue> GetConfigWithoutTestingExperiment() { }

	public override IDictionary<String, RemoteConfigValue> GetTestExperimentConfig() { }

	[AsyncStateMachine(typeof(<InitModule>d__66))]
	public override Task InitModule() { }

	[AsyncStateMachine(typeof(<InvalidateActiveConfig>d__69))]
	public override Task InvalidateActiveConfig() { }

	private bool IsTestingExperiment() { }

	[AsyncStateMachine(typeof(<PeopleService_OnUserCardChange>d__93))]
	private Task PeopleService_OnUserCardChange() { }

	private void ProcessFoundExperiments(Int64[] suitableExperimentIds) { }

	[AsyncStateMachine(typeof(<ResetActiveConfigData>d__68))]
	public override Task ResetActiveConfigData() { }

	[AsyncStateMachine(typeof(<ResetConfig>d__67))]
	public override Task ResetConfig() { }

	private void RestartSearchExperiment(bool toDefaults = false) { }

	private void SaveUpdatedExperimentKeys(ABTestsExperimentMarkerEntity experimentMarker) { }

	private void SearchSuitableExperiment(EventEntry eventEntry) { }

	public override void set_DefaultParams(IDictionary<String, Object> value) { }

	public override void set_GroupDefinitionWaiting(double value) { }

	[CompilerGenerated]
	public override void set_OnRemoteConfigChange(Action<ERemoteConfigChangeResult, Error> value) { }

	[CompilerGenerated]
	public override void set_OnRemoteConfigDeleteExperiment(Action value) { }

	[CompilerGenerated]
	public override void set_OnRemoteConfigPrepare(Action value) { }

	[CompilerGenerated]
	public override void set_OnRemoteConfigReceive(Action<ERemoteConfigReceiveResult> value) { }

	[CompilerGenerated]
	public override void set_OnRemoteConfigUpdate(Action<IDictionary`2<String, ERemoteConfigSource>> value) { }

	public override void set_RemoteConfigWaiting(double value) { }

	[CompilerGenerated]
	public override void set_ToInit(bool value) { }

	public override void SetCurrentUserLevel(Nullable<Int32> level) { }

	private void StartReportSending() { }

	private void StartSearchExperiment() { }

	private void StopAndRestart(Int64[] experimentIds, bool toDefaults = false) { }

	private void TryActivateExperiment(ABTestsExperimentMarkerEntity experimentMarker) { }

	private void TryIntersectionParameters(ABTestsExperimentMarkerEntity experimentMarker) { }

	[AsyncStateMachine(typeof(<TrySearchLocalExperiment>d__77))]
	private Task<Boolean> TrySearchLocalExperiment() { }

	private bool TryUpdateParametersOnActiveExperiment() { }

	[AsyncStateMachine(typeof(<UpdateAudienceState>d__83))]
	private Task UpdateAudienceState(UserDataJson userData) { }

	private bool UpdateConfig(ABTestsExperimentMarkerEntity marker = null) { }

	private IDictionary<String, ERemoteConfigSource> UpdateKeysWithActiveExperiment(String[] experimentKeys, RemoteConfigDiff remoteConfigDiff, bool experimentIsExpired) { }

	[AsyncStateMachine(typeof(<UserService_OnLevelChanged>d__94))]
	private Task UserService_OnLevelChanged() { }

	[AsyncStateMachine(typeof(<UserService_OnUserChanged>d__95))]
	private Task UserService_OnUserChanged(UserEntry previousUser) { }

	private Task UserService_OnUserDeleted(Int64[] userIds) { }

}

