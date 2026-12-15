namespace DevToDev.Analytics.Platform;

internal interface IPlatformAnalytics
{

	public DTDLogLevel LogLevel
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public void AdImpression(string network, double revenue, string placement, string unit) { }

	public void CoppaControlEnable() { }

	public void CurrencyAccrual(string currencyName, int currencyAmount, string source, DTDAccrualType accrualType) { }

	public void CurrentBalance(Dictionary<String, Int64> balance) { }

	public void CustomEvent(string eventName) { }

	public void CustomEvent(string eventName, DTDCustomEventParameters parameters) { }

	public void DestroySDK() { }

	public void FinishProgressionEvent(string eventName, DTDFinishProgressionEventParameters parameters = null) { }

	public DTDLogLevel get_LogLevel() { }

	public void GetApplicationVersion(Action<String> onGetApplicationVersionCallback) { }

	public void GetCurrentLevel(Action<Int32> onGetCurrentLevelCallback) { }

	public void GetDeviceId(Action<String> onDeviceIdCallback) { }

	public String[] GetFallbackProxyUrls() { }

	public void GetSdkVersion(Action<String> onGetSdkVersionCallback) { }

	public void GetTrackingAvailability(Action<Boolean> onGetTrackingAvailabilityCallback) { }

	public void GetUserId(Action<String> onGetUserIdCallback) { }

	public void Initialize(string appKey, DTDAnalyticsConfiguration analyticsConfiguration = null) { }

	public void InitializeWithRemoteConfig(string appKey, IDTDRemoteConfigListener configListener) { }

	public void InitializeWithRemoteConfig(string appKey, DTDAnalyticsConfiguration analyticsConfiguration, IDTDRemoteConfigListener configListener) { }

	public void IsRestoreTransactionHistoryRequired(Action<Boolean> resultCallback) { }

	public void LevelUp(int level, Dictionary<String, Int64> balance, Dictionary<String, Int64> spent, Dictionary<String, Int64> earned, Dictionary<String, Int64> bought) { }

	public void LevelUp(int level, Dictionary<String, Int64> resources) { }

	public void LevelUp(int level) { }

	public void OnDebugMessage(Action<Int32, String> onDebugHandler) { }

	public void OnFocusChanged(bool state) { }

	public void RealCurrencyPayment(string orderId, double price, string productId, string currencyCode) { }

	public void Referrer(Dictionary<DTDReferralProperty, String> referrerData) { }

	public void ReplaceUserId(string fromUserId, string toUserId) { }

	public void SendBufferedEvents() { }

	public void set_LogLevel(DTDLogLevel value) { }

	public void SetApplicationVersion(string version) { }

	public void SetCurrentLevel(int level) { }

	public void SetFallbackProxyUrls(String[] urls) { }

	public void SetIdentifiersListener(DTDIdentifiersListener listener) { }

	public void SetInitializationCompleteCallback(Action callback) { }

	public void SetSdkVersion(string version) { }

	public void SetTrackingAvailability(bool trackingValue) { }

	public void SetUserId(string userId) { }

	public void SocialNetworkConnect(DTDSocialNetwork socialNetwork) { }

	public void SocialNetworkPost(DTDSocialNetwork socialNetwork, string reason) { }

	public void StartActivity() { }

	public void StartProgressionEvent(string eventName, DTDStartProgressionEventParameters parameters = null) { }

	public void StopActivity() { }

	public void Tutorial(int step) { }

	public void VirtualCurrencyPayment(string purchaseId, string purchaseType, int purchaseAmount, int purchasePrice, string purchaseCurrency) { }

	public void VirtualCurrencyPayment(string purchaseId, string purchaseType, int purchaseAmount, Dictionary<String, Int32> resources) { }

}

