namespace DevToDev.Core.Internal.Modules.Analytics.Restriction;

internal class RestrictionAnalyticsModule : IRestrictionAnalyticsModule, IAnalyticsModule, IReleasable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair`2<String, Int32>, String> <>9__38_0; //Field offset: 0x8
		public static Func<KeyValuePair`2<String, Int32>, Int64> <>9__38_1; //Field offset: 0x10
		public static Func<KeyValuePair`2<String, Int64>, String> <>9__38_2; //Field offset: 0x18
		public static Func<KeyValuePair`2<String, Int64>, Int32> <>9__38_3; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal string <VirtualCurrencyPayment>b__38_0(KeyValuePair<String, Int32> x) { }

		internal long <VirtualCurrencyPayment>b__38_1(KeyValuePair<String, Int32> x) { }

		internal string <VirtualCurrencyPayment>b__38_2(KeyValuePair<String, Int64> x) { }

		internal int <VirtualCurrencyPayment>b__38_3(KeyValuePair<String, Int64> x) { }

	}

	[CompilerGenerated]
	private struct <AdImpression>d__49 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public RestrictionAnalyticsModule <>4__this; //Field offset: 0x20
		public string network; //Field offset: 0x28
		public string placement; //Field offset: 0x30
		public string unit; //Field offset: 0x38
		public double revenue; //Field offset: 0x40
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CoppaControlEnable>d__29 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public RestrictionAnalyticsModule <>4__this; //Field offset: 0x20
		private TaskAwaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CurrencyAccrual>d__41 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public RestrictionAnalyticsModule <>4__this; //Field offset: 0x20
		public string source; //Field offset: 0x28
		public string name; //Field offset: 0x30
		public int amount; //Field offset: 0x38
		public EAccrualType type; //Field offset: 0x40
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CurrentBalance>d__44 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public IReadOnlyDictionary<String, Int64> balance; //Field offset: 0x20
		public RestrictionAnalyticsModule <>4__this; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CustomEvent>d__34 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public IReadOnlyDictionary<String, Object> parameters; //Field offset: 0x20
		public RestrictionAnalyticsModule <>4__this; //Field offset: 0x28
		public string eventName; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <FinishProgressionEvent>d__36 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public RestrictionAnalyticsModule <>4__this; //Field offset: 0x20
		public string eventName; //Field offset: 0x28
		public int duration; //Field offset: 0x30
		public IReadOnlyDictionary<String, Int64> spent; //Field offset: 0x38
		public IReadOnlyDictionary<String, Int64> earned; //Field offset: 0x40
		public bool successfulCompletion; //Field offset: 0x48
		private TaskAwaiter <>u__1; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetApplicationVersion>d__20 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<String> <>t__builder; //Field offset: 0x8
		public RestrictionAnalyticsModule <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter<String> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetCurrentLevel>d__25 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Int32> <>t__builder; //Field offset: 0x8
		public RestrictionAnalyticsModule <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter<Int32> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetDeviceId>d__19 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<String> <>t__builder; //Field offset: 0x8
		public RestrictionAnalyticsModule <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter<String> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetTrackingAvailability>d__27 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		public RestrictionAnalyticsModule <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter<Boolean> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetUserId>d__22 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<String> <>t__builder; //Field offset: 0x8
		public RestrictionAnalyticsModule <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter<String> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Initialize>d__30 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public RestrictionAnalyticsModule <>4__this; //Field offset: 0x20
		public string appKey; //Field offset: 0x28
		public Nullable<Int32> currentLevel; //Field offset: 0x30
		public string userId; //Field offset: 0x38
		public string applicationVersion; //Field offset: 0x40
		public ELogLevel logLevel; //Field offset: 0x48
		public Nullable<Boolean> trackingAvailable; //Field offset: 0x4C
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <LevelUp>d__43 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public IReadOnlyDictionary<String, Int64> balances; //Field offset: 0x20
		public RestrictionAnalyticsModule <>4__this; //Field offset: 0x28
		public int level; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RealCurrencyPayment>d__45 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public RestrictionAnalyticsModule <>4__this; //Field offset: 0x20
		public string orderId; //Field offset: 0x28
		public string productId; //Field offset: 0x30
		public string currencyCode; //Field offset: 0x38
		public double price; //Field offset: 0x40
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Referrer>d__48 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public RestrictionAnalyticsModule <>4__this; //Field offset: 0x20
		public IReadOnlyDictionary<EReferralProperty, String> utmData; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ReplaceUserId>d__24 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public RestrictionAnalyticsModule <>4__this; //Field offset: 0x20
		public string fromUserId; //Field offset: 0x28
		public string toUserId; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SendBufferedEvents>d__31 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public RestrictionAnalyticsModule <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SetApplicationVersion>d__21 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public RestrictionAnalyticsModule <>4__this; //Field offset: 0x20
		public string applicationVersion; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SetCurrentLevel>d__26 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public RestrictionAnalyticsModule <>4__this; //Field offset: 0x20
		public int level; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SetIdentifiersListener>d__16 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public RestrictionAnalyticsModule <>4__this; //Field offset: 0x20
		public Action<Int64> listener; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SetInitializationCompleteCallback>d__17 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public RestrictionAnalyticsModule <>4__this; //Field offset: 0x20
		public Action callback; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SetTrackingAvailability>d__28 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public RestrictionAnalyticsModule <>4__this; //Field offset: 0x20
		public bool value; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SetUserCountingListener>d__18 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public RestrictionAnalyticsModule <>4__this; //Field offset: 0x20
		public Action<Boolean> listener; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SetUserId>d__23 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public RestrictionAnalyticsModule <>4__this; //Field offset: 0x20
		public string userId; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SocialNetworkConnect>d__46 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public RestrictionAnalyticsModule <>4__this; //Field offset: 0x20
		public string socialNetwork; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SocialNetworkPost>d__47 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public RestrictionAnalyticsModule <>4__this; //Field offset: 0x20
		public string socialNetwork; //Field offset: 0x28
		public string postReason; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <StartActivity>d__32 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public RestrictionAnalyticsModule <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <StartProgressionEvent>d__35 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public RestrictionAnalyticsModule <>4__this; //Field offset: 0x20
		public string eventName; //Field offset: 0x28
		public Nullable<Int32> difficulty; //Field offset: 0x30
		public string source; //Field offset: 0x38
		private TaskAwaiter <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <StopActivity>d__33 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public RestrictionAnalyticsModule <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Tutorial>d__42 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public RestrictionAnalyticsModule <>4__this; //Field offset: 0x20
		public int step; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <VirtualCurrencyPayment>d__37 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public RestrictionAnalyticsModule <>4__this; //Field offset: 0x20
		public string purchaseId; //Field offset: 0x28
		public string purchaseType; //Field offset: 0x30
		public int purchaseAmount; //Field offset: 0x38
		public string purchaseCurrency; //Field offset: 0x40
		public int purchasePrice; //Field offset: 0x48
		private TaskAwaiter <>u__1; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <VirtualCurrencyPayment>d__38 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public IReadOnlyDictionary<String, Int32> resources; //Field offset: 0x20
		public RestrictionAnalyticsModule <>4__this; //Field offset: 0x28
		public string purchaseId; //Field offset: 0x30
		public string purchaseType; //Field offset: 0x38
		public int purchaseAmount; //Field offset: 0x40
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private ILogicAnalyticsModule logic; //Field offset: 0x10
	private IValidator validator; //Field offset: 0x18
	private IBounder bounder; //Field offset: 0x20
	private readonly CurrencyValidator virtualCurrencyValidator; //Field offset: 0x28
	private readonly CurrencyValidator levelUpValidator; //Field offset: 0x30
	private readonly CurrencyValidator currentBalanceValidator; //Field offset: 0x38
	private readonly CurrencyValidator finishProgressionValidator; //Field offset: 0x40

	public override bool IsInitialized
	{
		 get { } //Length: 73
	}

	public RestrictionAnalyticsModule(ILogicAnalyticsModule logic, IValidator validator, IBounder bounder) { }

	[AsyncStateMachine(typeof(<AdImpression>d__49))]
	public override Task AdImpression(string network, double revenue, string placement, string unit) { }

	[AsyncStateMachine(typeof(<CoppaControlEnable>d__29))]
	public override Task CoppaControlEnable() { }

	[AsyncStateMachine(typeof(<CurrencyAccrual>d__41))]
	public override Task CurrencyAccrual(EAccrualType type, string source, string name, int amount) { }

	[AsyncStateMachine(typeof(<CurrentBalance>d__44))]
	public override Task CurrentBalance(IReadOnlyDictionary<String, Int64> balance) { }

	[AsyncStateMachine(typeof(<CustomEvent>d__34))]
	public override Task CustomEvent(string eventName, IReadOnlyDictionary<String, Object> parameters) { }

	[AsyncStateMachine(typeof(<FinishProgressionEvent>d__36))]
	public override Task FinishProgressionEvent(string eventName, bool successfulCompletion, int duration, IReadOnlyDictionary<String, Int64> spent, IReadOnlyDictionary<String, Int64> earned) { }

	public override bool get_IsInitialized() { }

	public override string GetActiveUserIdInternal() { }

	[AsyncStateMachine(typeof(<GetApplicationVersion>d__20))]
	public override Task<String> GetApplicationVersion() { }

	public override bool GetCountingFlagInternal() { }

	[AsyncStateMachine(typeof(<GetCurrentLevel>d__25))]
	public override Task<Int32> GetCurrentLevel() { }

	[AsyncStateMachine(typeof(<GetDeviceId>d__19))]
	public override Task<String> GetDeviceId() { }

	public override string GetSdkFolderPath() { }

	public override string GetSdkVersion() { }

	[AsyncStateMachine(typeof(<GetTrackingAvailability>d__27))]
	public override Task<Boolean> GetTrackingAvailability() { }

	[AsyncStateMachine(typeof(<GetUserId>d__22))]
	public override Task<String> GetUserId() { }

	public override IDictionary<String, Int32> GetUsersDataInternal() { }

	[AsyncStateMachine(typeof(<Initialize>d__30))]
	public override Task Initialize(string appKey, string platformKey, ELogLevel logLevel, Nullable<Int32> currentLevel, string userId, string applicationVersion, Nullable<Boolean> trackingAvailable) { }

	[AsyncStateMachine(typeof(<LevelUp>d__43))]
	public override Task LevelUp(int level, IReadOnlyDictionary<String, Int64> balances) { }

	private void NotifyThatMethodExecutionWasCanceled(string method) { }

	[AsyncStateMachine(typeof(<RealCurrencyPayment>d__45))]
	public override Task RealCurrencyPayment(string orderId, double price, string productId, string currencyCode) { }

	[AsyncStateMachine(typeof(<Referrer>d__48))]
	public override Task Referrer(IReadOnlyDictionary<EReferralProperty, String> utmData) { }

	public override void Release() { }

	[AsyncStateMachine(typeof(<ReplaceUserId>d__24))]
	public override Task ReplaceUserId(string fromUserId, string toUserId) { }

	[AsyncStateMachine(typeof(<SendBufferedEvents>d__31))]
	public override Task SendBufferedEvents() { }

	[AsyncStateMachine(typeof(<SetApplicationVersion>d__21))]
	public override Task SetApplicationVersion(string applicationVersion) { }

	[AsyncStateMachine(typeof(<SetCurrentLevel>d__26))]
	public override Task SetCurrentLevel(int level) { }

	[AsyncStateMachine(typeof(<SetIdentifiersListener>d__16))]
	public override Task SetIdentifiersListener(Action<Int64> listener) { }

	[AsyncStateMachine(typeof(<SetInitializationCompleteCallback>d__17))]
	public override Task SetInitializationCompleteCallback(Action callback) { }

	[AsyncStateMachine(typeof(<SetTrackingAvailability>d__28))]
	public override Task SetTrackingAvailability(bool value) { }

	[AsyncStateMachine(typeof(<SetUserCountingListener>d__18))]
	public override Task SetUserCountingListener(Action<Boolean> listener) { }

	[AsyncStateMachine(typeof(<SetUserId>d__23))]
	public override Task SetUserId(string userId) { }

	[AsyncStateMachine(typeof(<SocialNetworkConnect>d__46))]
	public override Task SocialNetworkConnect(string socialNetwork) { }

	[AsyncStateMachine(typeof(<SocialNetworkPost>d__47))]
	public override Task SocialNetworkPost(string socialNetwork, string postReason) { }

	[AsyncStateMachine(typeof(<StartActivity>d__32))]
	public override Task StartActivity() { }

	[AsyncStateMachine(typeof(<StartProgressionEvent>d__35))]
	public override Task StartProgressionEvent(string eventName, Nullable<Int32> difficulty, string source) { }

	[AsyncStateMachine(typeof(<StopActivity>d__33))]
	public override Task StopActivity() { }

	[AsyncStateMachine(typeof(<Tutorial>d__42))]
	public override Task Tutorial(int step) { }

	private bool ValidateAllEventsExcluding(string method) { }

	private bool ValidateEventExcluding(string method, string eventKey, TParameter parameter) { }

	private bool ValidateInitialization(string method) { }

	private bool ValidateResourceKey(CurrencyValidator currencyValidator, string boundedKey) { }

	private Dictionary<String, Int64> ValidateResources(string method, string resourcesName, IReadOnlyDictionary<String, Int64> resources, CurrencyValidator currencyValidator, int keyLength, ValueTuple<Int64, Int64> valueInterval) { }

	private bool ValidateSessionActivity(string method) { }

	private bool ValidateTracking(string method) { }

	[AsyncStateMachine(typeof(<VirtualCurrencyPayment>d__38))]
	public override Task VirtualCurrencyPayment(string purchaseId, string purchaseType, int purchaseAmount, IReadOnlyDictionary<String, Int32> resources) { }

	[AsyncStateMachine(typeof(<VirtualCurrencyPayment>d__37))]
	public override Task VirtualCurrencyPayment(string purchaseId, string purchaseType, int purchaseAmount, int purchasePrice, string purchaseCurrency) { }

}

