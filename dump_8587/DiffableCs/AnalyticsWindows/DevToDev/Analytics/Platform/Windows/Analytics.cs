namespace DevToDev.Analytics.Platform.Windows;

internal class Analytics : IPlatformAnalytics
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static DTDUserCountingListener <>9__11_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <SetUserCountingListener>b__11_0(bool userCounting) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		public bool userCounting; //Field offset: 0x10

		public <>c__DisplayClass11_0() { }

		internal void <SetUserCountingListener>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass18_0
	{
		public Action<String> onDeviceIdCallback; //Field offset: 0x10
		public string deviceId; //Field offset: 0x18

		public <>c__DisplayClass18_0() { }

		internal void <GetDeviceId>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0
	{
		public Action<String> onGetApplicationVersionCallback; //Field offset: 0x10
		public string applicationVersion; //Field offset: 0x18

		public <>c__DisplayClass19_0() { }

		internal void <GetApplicationVersion>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass20_0
	{
		public Action<String> onGetSdkVersionCallback; //Field offset: 0x10
		public string sdkVersion; //Field offset: 0x18

		public <>c__DisplayClass20_0() { }

		internal void <GetSdkVersion>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_0
	{
		public Action<String> onGetUserIdCallback; //Field offset: 0x10
		public string userId; //Field offset: 0x18

		public <>c__DisplayClass21_0() { }

		internal void <GetUserId>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass22_0
	{
		public Action<Int32> onGetCurrentLevelCallback; //Field offset: 0x10
		public int level; //Field offset: 0x18

		public <>c__DisplayClass22_0() { }

		internal void <GetCurrentLevel>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_0
	{
		public Action<Int64> onGetCurrentLevelCallback; //Field offset: 0x10
		public int currentLevel; //Field offset: 0x18

		public <>c__DisplayClass23_0() { }

		internal void <GetCurrentLevel>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass24_0
	{
		public Action<Boolean> onGetTrackingAvailabilityCallback; //Field offset: 0x10
		public bool trackingAvailability; //Field offset: 0x18

		public <>c__DisplayClass24_0() { }

		internal void <GetTrackingAvailability>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass48_0
	{
		public Action callback; //Field offset: 0x10

		public <>c__DisplayClass48_0() { }

		internal void <SetInitializationCompleteCallback>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass49_0
	{
		public DTDIdentifiersListener listener; //Field offset: 0x10

		public <>c__DisplayClass49_0() { }

		internal void <SetIdentifiersListener>b__0(long devtodevId) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass51_0
	{
		public Action<Int32, String> onDebugHandler; //Field offset: 0x10

		public <>c__DisplayClass51_0() { }

		internal void <OnDebugMessage>b__0(DTDLogLevel logLevel, object obj, string str) { }

	}

	[CompilerGenerated]
	private struct <GetApplicationVersion>d__19 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public Action<String> onGetApplicationVersionCallback; //Field offset: 0x28
		private <>c__DisplayClass19_0 <>8__1; //Field offset: 0x30
		private ConfiguredTaskAwaiter<String> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetCurrentLevel>d__22 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public Action<Int32> onGetCurrentLevelCallback; //Field offset: 0x28
		private <>c__DisplayClass22_0 <>8__1; //Field offset: 0x30
		private ConfiguredTaskAwaiter<Int32> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetCurrentLevel>d__23 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public Action<Int64> onGetCurrentLevelCallback; //Field offset: 0x28
		private <>c__DisplayClass23_0 <>8__1; //Field offset: 0x30
		private ConfiguredTaskAwaiter<Int32> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetDeviceId>d__18 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public Action<String> onDeviceIdCallback; //Field offset: 0x28
		private <>c__DisplayClass18_0 <>8__1; //Field offset: 0x30
		private ConfiguredTaskAwaiter<String> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetTrackingAvailability>d__24 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public Action<Boolean> onGetTrackingAvailabilityCallback; //Field offset: 0x28
		private <>c__DisplayClass24_0 <>8__1; //Field offset: 0x30
		private ConfiguredTaskAwaiter<Boolean> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetUserId>d__21 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public Action<String> onGetUserIdCallback; //Field offset: 0x28
		private <>c__DisplayClass21_0 <>8__1; //Field offset: 0x30
		private ConfiguredTaskAwaiter<String> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private static String[] fallbackUrls; //Field offset: 0x0

	public override DTDLogLevel LogLevel
	{
		 get { } //Length: 305
		 set { } //Length: 115
	}

	private static Analytics() { }

	public Analytics() { }

	public override void AdImpression(string network, double revenue, string placement, string unit) { }

	public override void CoppaControlEnable() { }

	public override void CurrencyAccrual(string currencyName, int currencyAmount, string source, DTDAccrualType accrualType) { }

	public override void CurrentBalance(Dictionary<String, Int64> balance) { }

	public override void CustomEvent(string eventName) { }

	public override void CustomEvent(string eventName, DTDCustomEventParameters parameters) { }

	public override void DestroySDK() { }

	public override void FinishProgressionEvent(string eventName, DTDFinishProgressionEventParameters parameters) { }

	public void FinishProgressionEvent(string eventName) { }

	public override DTDLogLevel get_LogLevel() { }

	[AsyncStateMachine(typeof(<GetApplicationVersion>d__19))]
	public override void GetApplicationVersion(Action<String> onGetApplicationVersionCallback) { }

	[AsyncStateMachine(typeof(<GetCurrentLevel>d__23))]
	public void GetCurrentLevel(Action<Int64> onGetCurrentLevelCallback) { }

	[AsyncStateMachine(typeof(<GetCurrentLevel>d__22))]
	public override void GetCurrentLevel(Action<Int32> onGetCurrentLevelCallback) { }

	[AsyncStateMachine(typeof(<GetDeviceId>d__18))]
	public override void GetDeviceId(Action<String> onDeviceIdCallback) { }

	public override String[] GetFallbackProxyUrls() { }

	public override void GetSdkVersion(Action<String> onGetSdkVersionCallback) { }

	[AsyncStateMachine(typeof(<GetTrackingAvailability>d__24))]
	public override void GetTrackingAvailability(Action<Boolean> onGetTrackingAvailabilityCallback) { }

	[AsyncStateMachine(typeof(<GetUserId>d__21))]
	public override void GetUserId(Action<String> onGetUserIdCallback) { }

	public void Initialize(string appKey) { }

	public override void Initialize(string appKey, DTDAnalyticsConfiguration analyticsConfiguration) { }

	public override void InitializeWithRemoteConfig(string appKey, IDTDRemoteConfigListener configListener) { }

	public override void InitializeWithRemoteConfig(string appKey, DTDAnalyticsConfiguration analyticsConfiguration, IDTDRemoteConfigListener configListener) { }

	public override void IsRestoreTransactionHistoryRequired(Action<Boolean> resultCallback) { }

	public override void LevelUp(int level) { }

	public override void LevelUp(int level, Dictionary<String, Int64> resources) { }

	public override void LevelUp(int level, Dictionary<String, Int64> balance, Dictionary<String, Int64> spent, Dictionary<String, Int64> earned, Dictionary<String, Int64> bought) { }

	private static void OnChangedUserCounting(bool userCounting) { }

	public override void OnDebugMessage(Action<Int32, String> onDebugHandler) { }

	public override void OnFocusChanged(bool state) { }

	public override void RealCurrencyPayment(string orderId, double price, string productionId, string currencyCode) { }

	public override void Referrer(Dictionary<DTDReferralProperty, String> referrerData) { }

	public override void ReplaceUserId(string fromUserId, string toUserId) { }

	public override void SendBufferedEvents() { }

	public override void set_LogLevel(DTDLogLevel value) { }

	public override void SetApplicationVersion(string version) { }

	public override void SetCurrentLevel(int level) { }

	public override void SetFallbackProxyUrls(String[] urls) { }

	public override void SetIdentifiersListener(DTDIdentifiersListener listener) { }

	public override void SetInitializationCompleteCallback(Action callback) { }

	public override void SetSdkVersion(string version) { }

	public override void SetTrackingAvailability(bool trackingValue) { }

	private static void SetUserCountingListener() { }

	public override void SetUserId(string userId) { }

	public override void SocialNetworkConnect(DTDSocialNetwork socialNetwork) { }

	public override void SocialNetworkPost(DTDSocialNetwork socialNetwork, string reason) { }

	public override void StartActivity() { }

	public void StartProgressionEvent(string eventName) { }

	public override void StartProgressionEvent(string eventName, DTDStartProgressionEventParameters parameters) { }

	public void StartPushService() { }

	public override void StopActivity() { }

	public override void Tutorial(int step) { }

	public override void VirtualCurrencyPayment(string purchaseId, string purchaseType, int purchaseAmount, Dictionary<String, Int32> resources) { }

	public override void VirtualCurrencyPayment(string purchaseId, string purchaseType, int purchaseAmount, int purchasePrice, string purchaseCurrency) { }

}

