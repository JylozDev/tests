namespace DevToDev.Analytics.Internal.Core;

internal class AnalyticsProxy : IPlatformAnalytics
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair`2<String, Int32>, Boolean> <>9__23_0; //Field offset: 0x8
		public static Func<String, KeyValuePair`2<String, Int32>, String> <>9__45_1; //Field offset: 0x10
		public static Action<Int32, String> <>9__60_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal void <OnDebugMessage>b__60_0(int intLogLevel, string message) { }

		internal bool <SwitchToDefault>b__23_0(KeyValuePair<String, Int32> pair) { }

		internal string <VirtualCurrencyPayment>b__45_1(string current, KeyValuePair<String, Int32> res) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_0
	{
		public AnalyticsProxy <>4__this; //Field offset: 0x10
		public string network; //Field offset: 0x18
		public double revenue; //Field offset: 0x20
		public string placement; //Field offset: 0x28
		public string unit; //Field offset: 0x30

		public <>c__DisplayClass15_0() { }

		internal void <AdImpression>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass16_0
	{
		public AnalyticsProxy <>4__this; //Field offset: 0x10
		public Action callback; //Field offset: 0x18

		public <>c__DisplayClass16_0() { }

		internal void <SetInitializationCompleteCallback>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass17_0
	{
		public AnalyticsProxy <>4__this; //Field offset: 0x10
		public string fromUserId; //Field offset: 0x18
		public string toUserId; //Field offset: 0x20

		public <>c__DisplayClass17_0() { }

		internal void <ReplaceUserId>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass18_0
	{
		public AnalyticsProxy <>4__this; //Field offset: 0x10
		public string appKey; //Field offset: 0x18
		public DTDAnalyticsConfiguration analyticsConfiguration; //Field offset: 0x20
		public string validAppKey; //Field offset: 0x28

		public <>c__DisplayClass18_0() { }

		internal void <Initialize>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass27_0
	{
		public AnalyticsProxy <>4__this; //Field offset: 0x10
		public DTDIdentifiersListener listener; //Field offset: 0x18

		public <>c__DisplayClass27_0() { }

		internal void <SetIdentifiersListener>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass28_0
	{
		public AnalyticsProxy <>4__this; //Field offset: 0x10
		public string userId; //Field offset: 0x18

		public <>c__DisplayClass28_0() { }

		internal void <SetUserId>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass29_0
	{
		public AnalyticsProxy <>4__this; //Field offset: 0x10
		public string version; //Field offset: 0x18

		public <>c__DisplayClass29_0() { }

		internal void <SetSdkVersion>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass30_0
	{
		public Action<DTDLogLevel> onLogLevelCallback; //Field offset: 0x10
		public AnalyticsProxy <>4__this; //Field offset: 0x18

		public <>c__DisplayClass30_0() { }

		internal void <GetLogLevel>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass31_0
	{
		public AnalyticsProxy <>4__this; //Field offset: 0x10
		public string eventName; //Field offset: 0x18

		public <>c__DisplayClass31_0() { }

		internal void <CustomEvent>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass32_0
	{
		public DTDCustomEventParameters parameters; //Field offset: 0x10
		public AnalyticsProxy <>4__this; //Field offset: 0x18
		public string eventName; //Field offset: 0x20

		public <>c__DisplayClass32_0() { }

		internal void <CustomEvent>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass33_0
	{
		public AnalyticsProxy <>4__this; //Field offset: 0x10
		public int level; //Field offset: 0x18

		public <>c__DisplayClass33_0() { }

		internal void <SetCurrentLevel>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass34_0
	{
		public AnalyticsProxy <>4__this; //Field offset: 0x10
		public bool trackingValue; //Field offset: 0x18

		public <>c__DisplayClass34_0() { }

		internal void <SetTrackingAvailability>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass35_0
	{
		public AnalyticsProxy <>4__this; //Field offset: 0x10
		public string version; //Field offset: 0x18

		public <>c__DisplayClass35_0() { }

		internal void <SetApplicationVersion>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass36_0
	{
		public AnalyticsProxy <>4__this; //Field offset: 0x10
		public Action<String> onGetApplicationVersionCallback; //Field offset: 0x18

		public <>c__DisplayClass36_0() { }

		internal void <GetApplicationVersion>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass40_0
	{
		public AnalyticsProxy <>4__this; //Field offset: 0x10
		public Action<String> onDeviceIdCallback; //Field offset: 0x18

		public <>c__DisplayClass40_0() { }

		internal void <GetDeviceId>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass41_0
	{
		public AnalyticsProxy <>4__this; //Field offset: 0x10
		public Action<Int32> onGetCurrentLevelCallback; //Field offset: 0x18

		public <>c__DisplayClass41_0() { }

		internal void <GetCurrentLevel>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass42_0
	{
		public Action<String> onGetSdkVersionCallback; //Field offset: 0x10

		public <>c__DisplayClass42_0() { }

		internal void <GetSdkVersion>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass43_0
	{
		public AnalyticsProxy <>4__this; //Field offset: 0x10
		public Action<Boolean> onGetTrackingAvailabilityCallback; //Field offset: 0x18

		public <>c__DisplayClass43_0() { }

		internal void <GetTrackingAvailability>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass44_0
	{
		public AnalyticsProxy <>4__this; //Field offset: 0x10
		public Action<String> onGetUserIdCallback; //Field offset: 0x18

		public <>c__DisplayClass44_0() { }

		internal void <GetUserId>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass45_0
	{
		public AnalyticsProxy <>4__this; //Field offset: 0x10
		public string purchaseId; //Field offset: 0x18
		public string purchaseType; //Field offset: 0x20
		public int purchaseAmount; //Field offset: 0x28
		public Dictionary<String, Int32> copyResources; //Field offset: 0x30

		public <>c__DisplayClass45_0() { }

		internal void <VirtualCurrencyPayment>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass47_0
	{
		public AnalyticsProxy <>4__this; //Field offset: 0x10
		public string currencyName; //Field offset: 0x18
		public int currencyAmount; //Field offset: 0x20
		public string source; //Field offset: 0x28
		public DTDAccrualType accrualType; //Field offset: 0x30

		public <>c__DisplayClass47_0() { }

		internal void <CurrencyAccrual>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass48_0
	{
		public AnalyticsProxy <>4__this; //Field offset: 0x10
		public int level; //Field offset: 0x18

		public <>c__DisplayClass48_0() { }

		internal void <LevelUp>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass49_0
	{
		public AnalyticsProxy <>4__this; //Field offset: 0x10
		public int level; //Field offset: 0x18
		public Dictionary<String, Int64> balanceCopy; //Field offset: 0x20
		public Dictionary<String, Int64> spentCopy; //Field offset: 0x28
		public Dictionary<String, Int64> earnedCopy; //Field offset: 0x30
		public Dictionary<String, Int64> boughtCopy; //Field offset: 0x38

		public <>c__DisplayClass49_0() { }

		internal void <LevelUp>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass50_0
	{
		public Dictionary<String, Int64> resources; //Field offset: 0x10
		public AnalyticsProxy <>4__this; //Field offset: 0x18
		public int level; //Field offset: 0x20

		public <>c__DisplayClass50_0() { }

		internal void <LevelUp>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass51_0
	{
		public AnalyticsProxy <>4__this; //Field offset: 0x10
		public Dictionary<String, Int64> balance; //Field offset: 0x18

		public <>c__DisplayClass51_0() { }

		internal void <CurrentBalance>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass52_0
	{
		public AnalyticsProxy <>4__this; //Field offset: 0x10
		public Dictionary<DTDReferralProperty, String> referrerCopy; //Field offset: 0x18

		public <>c__DisplayClass52_0() { }

		internal void <Referrer>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass53_0
	{
		public AnalyticsProxy <>4__this; //Field offset: 0x10
		public int step; //Field offset: 0x18

		public <>c__DisplayClass53_0() { }

		internal void <Tutorial>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass54_0
	{
		public DTDStartProgressionEventParameters parameters; //Field offset: 0x10
		public AnalyticsProxy <>4__this; //Field offset: 0x18
		public string eventName; //Field offset: 0x20

		public <>c__DisplayClass54_0() { }

		internal void <StartProgressionEvent>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass55_0
	{
		public DTDFinishProgressionEventParameters parameters; //Field offset: 0x10
		public AnalyticsProxy <>4__this; //Field offset: 0x18
		public string eventName; //Field offset: 0x20

		public <>c__DisplayClass55_0() { }

		internal void <FinishProgressionEvent>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass57_0
	{
		public AnalyticsProxy <>4__this; //Field offset: 0x10
		public DTDSocialNetwork socialNetwork; //Field offset: 0x18

		public <>c__DisplayClass57_0() { }

		internal void <SocialNetworkConnect>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass58_0
	{
		public AnalyticsProxy <>4__this; //Field offset: 0x10
		public DTDSocialNetwork socialNetwork; //Field offset: 0x18
		public string reason; //Field offset: 0x20

		public <>c__DisplayClass58_0() { }

		internal void <SocialNetworkPost>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass59_0
	{
		public AnalyticsProxy <>4__this; //Field offset: 0x10
		public string orderId; //Field offset: 0x18
		public double price; //Field offset: 0x20
		public string productId; //Field offset: 0x28
		public string currencyCode; //Field offset: 0x30

		public <>c__DisplayClass59_0() { }

		internal void <RealCurrencyPayment>b__0() { }

	}

	private IPlatformAnalytics platformAnalytics; //Field offset: 0x10
	private readonly DTDMigrator migrator; //Field offset: 0x18
	private DTDIdentifiersListener onIdReceived; //Field offset: 0x20
	private Action onInitializationCompleted; //Field offset: 0x28
	private bool coppaControlEnable; //Field offset: 0x30

	public override DTDLogLevel LogLevel
	{
		 get { } //Length: 204
		 set { } //Length: 76
	}

	private IPlatformAnalytics PlatformAnalytics
	{
		private get { } //Length: 422
	}

	public AnalyticsProxy() { }

	[CompilerGenerated]
	private void <SendBufferedEvents>b__56_0() { }

	[CompilerGenerated]
	private void <StartActivity>b__37_0() { }

	public override void AdImpression(string network, double revenue, string placement, string unit) { }

	private DTDLogLevel ConvertFromELogLevel(ELogLevel eLogLevel) { }

	private ELogLevel ConvertToELogLevel(DTDLogLevel dtdLogLevel) { }

	public override void CoppaControlEnable() { }

	public override void CurrencyAccrual(string currencyName, int currencyAmount, string source, DTDAccrualType accrualType) { }

	public override void CurrentBalance(Dictionary<String, Int64> balance) { }

	public override void CustomEvent(string eventName, DTDCustomEventParameters parameters) { }

	public override void CustomEvent(string eventName) { }

	public override void DestroySDK() { }

	public override void FinishProgressionEvent(string eventName, DTDFinishProgressionEventParameters parameters = null) { }

	public override DTDLogLevel get_LogLevel() { }

	private IPlatformAnalytics get_PlatformAnalytics() { }

	public override void GetApplicationVersion(Action<String> onGetApplicationVersionCallback) { }

	public override void GetCurrentLevel(Action<Int32> onGetCurrentLevelCallback) { }

	public override void GetDeviceId(Action<String> onDeviceIdCallback) { }

	public override String[] GetFallbackProxyUrls() { }

	public void GetLogLevel(Action<DTDLogLevel> onLogLevelCallback) { }

	public override void GetSdkVersion(Action<String> onGetSdkVersionCallback) { }

	public override void GetTrackingAvailability(Action<Boolean> onGetTrackingAvailabilityCallback) { }

	public override void GetUserId(Action<String> onGetUserIdCallback) { }

	public override void Initialize(string appKey, DTDAnalyticsConfiguration analyticsConfiguration = null) { }

	public override void InitializeWithRemoteConfig(string appKey, IDTDRemoteConfigListener configListener) { }

	public override void InitializeWithRemoteConfig(string appKey, DTDAnalyticsConfiguration analyticsConfiguration, IDTDRemoteConfigListener configListener) { }

	public override void IsRestoreTransactionHistoryRequired(Action<Boolean> resultCallback) { }

	public override void LevelUp(int level, Dictionary<String, Int64> resources) { }

	public override void LevelUp(int level, Dictionary<String, Int64> balance, Dictionary<String, Int64> spent, Dictionary<String, Int64> earned, Dictionary<String, Int64> bought) { }

	public override void LevelUp(int level) { }

	public override void OnDebugMessage(Action<Int32, String> onDebugHandler) { }

	public override void OnFocusChanged(bool state) { }

	public override void RealCurrencyPayment(string orderId, double price, string productId, string currencyCode) { }

	public override void Referrer(Dictionary<DTDReferralProperty, String> referrer) { }

	private static void RenameActiveUser(string oldUserId, string newUserId, AppConfigRecord appConfig, bool toDefault = false) { }

	private void RenameUserAndApply(AppConfigRecord config, string oldUserId, string newUserId, bool toDefault = false) { }

	public override void ReplaceUserId(string fromUserId, string toUserId) { }

	private void ResolveUserAndApplyRemoteConfig(string userId, AppConfigRecord appConfig) { }

	public override void SendBufferedEvents() { }

	public override void set_LogLevel(DTDLogLevel value) { }

	public override void SetApplicationVersion(string version) { }

	private void SetCoreSettings() { }

	public override void SetCurrentLevel(int level) { }

	public override void SetFallbackProxyUrls(String[] urls) { }

	public override void SetIdentifiersListener(DTDIdentifiersListener listener) { }

	public override void SetInitializationCompleteCallback(Action callback) { }

	public override void SetSdkVersion(string version) { }

	public override void SetTrackingAvailability(bool trackingValue) { }

	public override void SetUserId(string userId) { }

	public override void SocialNetworkConnect(DTDSocialNetwork socialNetwork) { }

	public override void SocialNetworkPost(DTDSocialNetwork socialNetwork, string reason) { }

	public override void StartActivity() { }

	public override void StartProgressionEvent(string eventName, DTDStartProgressionEventParameters parameters = null) { }

	public override void StopActivity() { }

	private void SwitchToDefault(AppConfigRecord appConfig) { }

	private void SwitchUser(string toUserId, AppConfigRecord appConfig) { }

	public override void Tutorial(int step) { }

	public override void VirtualCurrencyPayment(string purchaseId, string purchaseType, int purchaseAmount, int purchasePrice, string purchaseCurrency) { }

	public override void VirtualCurrencyPayment(string purchaseId, string purchaseType, int purchaseAmount, Dictionary<String, Int32> resources) { }

}

