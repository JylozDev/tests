namespace DevToDev.Analytics.UnityWrapper.Windows;

internal static class DTDAnalytics
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public Action<DTDLogLevel, Object, String> handler; //Field offset: 0x10

		public <>c__DisplayClass1_0() { }

		internal void <SetLogMessageEventHandler>b__0(ELogLevel level, object sender, string message) { }

	}

	[CompilerGenerated]
	private struct <GetApplicationVersion>d__21 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<String> <>t__builder; //Field offset: 0x8
		private TaskAwaiter<String> <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetCurrentLevel>d__28 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Int32> <>t__builder; //Field offset: 0x8
		private TaskAwaiter<Int32> <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetDeviceId>d__20 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<String> <>t__builder; //Field offset: 0x8
		private TaskAwaiter<String> <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetFallbackProxyUrls>d__11 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public Action<String[]> onResult; //Field offset: 0x28
		private ConfiguredTaskAwaiter<String[]> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetTestCustomUrl>d__9 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public Action<String> onResult; //Field offset: 0x28
		private ConfiguredTaskAwaiter<String> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetTestProxyUrl>d__7 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public Action<String> onResult; //Field offset: 0x28
		private ConfiguredTaskAwaiter<String> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetTrackingAvailability>d__23 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		private TaskAwaiter<Boolean> <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetUserId>d__25 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<String> <>t__builder; //Field offset: 0x8
		private TaskAwaiter<String> <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	public static DTDLogLevel LogLevel
	{
		 get { } //Length: 79
		 set { } //Length: 195
	}

	public static string SdkFolderPath
	{
		 get { } //Length: 73
	}

	private static DTDAnalytics() { }

	public static void AdImpression(string network, double revenue, string placement, string unit) { }

	public static void CurrencyAccrual(string currencyName, int currencyAmount, string source, DTDAccrualType accrualType) { }

	public static void CurrentBalance(IDictionary<String, Int64> balance) { }

	public static void CustomEvent(string eventName) { }

	public static void CustomEvent(string eventName, DTDCustomEventParameters parameters) { }

	public static void Deinitialize() { }

	public static void FinishProgressionEvent(string eventName, DTDFinishProgressionEventParameters parameters) { }

	public static void FinishProgressionEvent(string eventName) { }

	public static DTDLogLevel get_LogLevel() { }

	public static string get_SdkFolderPath() { }

	internal static string GetActiveUserIdInternal() { }

	[AsyncStateMachine(typeof(<GetApplicationVersion>d__21))]
	public static Task<String> GetApplicationVersion() { }

	internal static bool GetCountingFlagInternal() { }

	[AsyncStateMachine(typeof(<GetCurrentLevel>d__28))]
	public static Task<Int32> GetCurrentLevel() { }

	[AsyncStateMachine(typeof(<GetDeviceId>d__20))]
	public static Task<String> GetDeviceId() { }

	[AsyncStateMachine(typeof(<GetFallbackProxyUrls>d__11))]
	public static void GetFallbackProxyUrls(Action<String[]> onResult) { }

	internal static DTDRemoteConfigCollection GetRemoteConfigInternal() { }

	public static string GetSdkVersion() { }

	[AsyncStateMachine(typeof(<GetTestCustomUrl>d__9))]
	public static void GetTestCustomUrl(Action<String> onResult) { }

	[AsyncStateMachine(typeof(<GetTestProxyUrl>d__7))]
	public static void GetTestProxyUrl(Action<String> onResult) { }

	[AsyncStateMachine(typeof(<GetTrackingAvailability>d__23))]
	public static Task<Boolean> GetTrackingAvailability() { }

	[AsyncStateMachine(typeof(<GetUserId>d__25))]
	public static Task<String> GetUserId() { }

	internal static IDictionary<String, Int32> GetUsersDataInternal() { }

	public static void Initialize(string appKey) { }

	public static void Initialize(string appKey, DTDAnalyticsConfiguration analyticsConfiguration) { }

	public static void InitializeWithRemoteConfig(string appKey, IDTDRemoteConfigListener abConfigListener) { }

	public static void InitializeWithRemoteConfig(string appKey, DTDAnalyticsConfiguration analyticsConfiguration, IDTDRemoteConfigListener abConfigListener) { }

	public static void LevelUp(int level, IDictionary<String, Int64> resources) { }

	public static void LevelUp(int level) { }

	public static void RealCurrencyPayment(string orderId, double price, string productId, string currencyCode) { }

	public static void Referrer(IDictionary<DTDReferralProperty, String> referrer) { }

	public static void ReplaceUserId(string fromUserId, string toUserId) { }

	public static void SendBufferedEvents() { }

	public static void set_LogLevel(DTDLogLevel value) { }

	public static void SetApplicationVersion(string version) { }

	public static void SetCurrentLevel(int level) { }

	public static void SetExcludeMigrationVersion(string version) { }

	public static void SetFallbackProxyUrls(String[] urls) { }

	public static void SetIdentifiersListener(DTDIdentifiersListener listener) { }

	public static void SetInitializationCompleteCallback(Action callback) { }

	public static void SetLogMessageEventHandler(Action<DTDLogLevel, Object, String> handler) { }

	public static void SetSdkVersion(string version) { }

	public static void SetTestCustomUrl(string url) { }

	public static void SetTestProxyUrl(string url) { }

	public static void SetTrackingAvailability(bool trackingValue) { }

	private static void SetupABConfigListener(IDTDRemoteConfigListener abConfigListener) { }

	public static void SetUserCountingListener(DTDUserCountingListener listener) { }

	public static void SetUserId(string value) { }

	public static void SocialNetworkConnect(DTDSocialNetwork socialNetwork) { }

	public static void SocialNetworkPost(DTDSocialNetwork socialNetwork, string reason) { }

	public static void StartActivity() { }

	public static void StartProgressionEvent(string eventName, DTDStartProgressionEventParameters parameters) { }

	public static void StartProgressionEvent(string eventName) { }

	public static void StopActivity() { }

	public static void TestLogs() { }

	public static void Tutorial(int step) { }

	public static void VirtualCurrencyPayment(string purchaseId, string purchaseType, int purchaseAmount, IDictionary<String, Int32> resources) { }

	public static void VirtualCurrencyPayment(string purchaseId, string purchaseType, int purchaseAmount, int purchasePrice, string purchaseCurrency) { }

}

