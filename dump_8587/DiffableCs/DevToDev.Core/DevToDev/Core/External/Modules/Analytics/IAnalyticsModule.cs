namespace DevToDev.Core.External.Modules.Analytics;

internal interface IAnalyticsModule : IReleasable
{

	public bool IsInitialized
	{
		 get { } //Length: 0
	}

	public Task AdImpression(string network, double revenue, string placement, string unit) { }

	public Task CoppaControlEnable() { }

	public Task CurrencyAccrual(EAccrualType type, string source, string name, int amount) { }

	public Task CurrentBalance(IReadOnlyDictionary<String, Int64> balance) { }

	public Task CustomEvent(string eventName, IReadOnlyDictionary<String, Object> parameters) { }

	public Task FinishProgressionEvent(string eventName, bool successfulCompletion, int duration, IReadOnlyDictionary<String, Int64> spent, IReadOnlyDictionary<String, Int64> earned) { }

	public bool get_IsInitialized() { }

	public string GetActiveUserIdInternal() { }

	public Task<String> GetApplicationVersion() { }

	public bool GetCountingFlagInternal() { }

	public Task<Int32> GetCurrentLevel() { }

	public Task<String> GetDeviceId() { }

	public string GetSdkFolderPath() { }

	public string GetSdkVersion() { }

	public Task<Boolean> GetTrackingAvailability() { }

	public Task<String> GetUserId() { }

	public IDictionary<String, Int32> GetUsersDataInternal() { }

	public Task Initialize(string appKey, string platformKey, ELogLevel logLevel, Nullable<Int32> currentLevel, string userId, string applicationVersion, Nullable<Boolean> trackingAvailable) { }

	public Task LevelUp(int level, IReadOnlyDictionary<String, Int64> balances) { }

	public Task RealCurrencyPayment(string orderId, double price, string productId, string currencyCode) { }

	public Task Referrer(IReadOnlyDictionary<EReferralProperty, String> utmData) { }

	public Task ReplaceUserId(string fromUserId, string toUserId) { }

	public Task SendBufferedEvents() { }

	public Task SetApplicationVersion(string applicationVersion) { }

	public Task SetCurrentLevel(int level) { }

	public Task SetIdentifiersListener(Action<Int64> listener) { }

	public Task SetInitializationCompleteCallback(Action callback) { }

	public Task SetTrackingAvailability(bool value) { }

	public Task SetUserCountingListener(Action<Boolean> listener) { }

	public Task SetUserId(string userId) { }

	public Task SocialNetworkConnect(string socialNetwork) { }

	public Task SocialNetworkPost(string socialNetwork, string postReason) { }

	public Task StartActivity() { }

	public Task StartProgressionEvent(string eventName, Nullable<Int32> difficulty, string source) { }

	public Task StopActivity() { }

	public Task Tutorial(int step) { }

	public Task VirtualCurrencyPayment(string purchaseId, string purchaseType, int purchaseAmount, IReadOnlyDictionary<String, Int32> purchasePrice) { }

	public Task VirtualCurrencyPayment(string purchaseId, string purchaseType, int purchaseAmount, int purchasePrice, string purchaseCurrency) { }

}

