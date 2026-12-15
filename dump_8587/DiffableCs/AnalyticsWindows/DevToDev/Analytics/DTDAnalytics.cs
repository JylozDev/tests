namespace DevToDev.Analytics;

public static class DTDAnalytics
{

	public static void AdImpression(string network, double revenue, string placement, string unit) { }

	public static void CoppaControlEnable() { }

	public static void CurrencyAccrual(string currencyName, int currencyAmount, string source, DTDAccrualType accrualType) { }

	public static void CurrentBalance(Dictionary<String, Int64> balance) { }

	public static void CustomEvent(string eventName) { }

	public static void CustomEvent(string eventName, DTDCustomEventParameters parameters) { }

	public static void FinishProgressionEvent(string eventName) { }

	public static void FinishProgressionEvent(string eventName, DTDFinishProgressionEventParameters parameters) { }

	public static void GetApplicationVersion(Action<String> onGetApplicationVersionCallback) { }

	public static void GetCurrentLevel(Action<Int32> onGetCurrentLevelCallback) { }

	public static void GetDeviceId(Action<String> onDeviceIdCallback) { }

	public static String[] GetFallbackProxyUrls() { }

	public static void GetLogLevel(Action<DTDLogLevel> onLogLevelCallback) { }

	public static void GetSdkVersion(Action<String> onGetSdkVersionCallback) { }

	public static void GetTrackingAvailability(Action<Boolean> onGetTrackingAvailabilityCallback) { }

	public static void GetUserId(Action<String> onGetUserIdCallback) { }

	public static void Initialize(string appKey) { }

	public static void Initialize(string appKey, DTDAnalyticsConfiguration analyticsConfiguration) { }

	public static void InitializeWithRemoteConfig(string appKey, DTDAnalyticsConfiguration analyticsConfiguration, IDTDRemoteConfigListener configListener) { }

	public static void InitializeWithRemoteConfig(string appKey, IDTDRemoteConfigListener configListener) { }

	public static void IsRestoreTransactionHistoryRequired(Action<Boolean> resultCallback) { }

	public static void LevelUp(int level, Dictionary<String, Int64> balance, Dictionary<String, Int64> spent, Dictionary<String, Int64> earned, Dictionary<String, Int64> bought) { }

	public static void LevelUp(int level) { }

	public static void LevelUp(int level, Dictionary<String, Int64> resources) { }

	internal static void OnFocusChanged(bool state) { }

	public static void RealCurrencyPayment(string orderId, double price, string productId, string currencyCode) { }

	public static void Referrer(Dictionary<DTDReferralProperty, String> referrer) { }

	public static void ReplaceUserId(string fromUserId, string toUserId) { }

	public static void SendBufferedEvents() { }

	public static void SetApplicationVersion(string version) { }

	public static void SetCurrentLevel(int level) { }

	public static void SetFallbackProxyUrls(String[] urls) { }

	public static void SetIdentifiersListener(DTDIdentifiersListener listener) { }

	public static void SetInitializationCompleteCallback(Action callback) { }

	public static void SetLogLevel(DTDLogLevel logLevel) { }

	public static void SetTrackingAvailability(bool trackingValue) { }

	public static void SetUserId(string userId) { }

	public static void SocialNetworkConnect(DTDSocialNetwork socialNetwork) { }

	public static void SocialNetworkPost(DTDSocialNetwork socialNetwork, string reason) { }

	public static void StartActivity() { }

	public static void StartProgressionEvent(string eventName, DTDStartProgressionEventParameters parameters) { }

	public static void StartProgressionEvent(string eventName) { }

	public static void StopActivity() { }

	public static void Tutorial(int step) { }

	public static void VirtualCurrencyPayment(string purchaseId, string purchaseType, int purchaseAmount, Dictionary<String, Int32> resources) { }

	public static void VirtualCurrencyPayment(string purchaseId, string purchaseType, int purchaseAmount, int purchasePrice, string purchaseCurrency) { }

}

