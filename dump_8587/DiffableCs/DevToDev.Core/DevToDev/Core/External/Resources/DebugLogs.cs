namespace DevToDev.Core.External.Resources;

internal static class DebugLogs
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ABTestsExperimentJson, String> <>9__33_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <AbTestsRemoteConfigReceived>b__33_0(ABTestsExperimentJson x) { }

	}


	public static string AbTestsRemoteConfigReceived(string userId, long version, ABTestsExperimentJson[] experiments) { }

	public static string ActivityHasAlreadyStarted() { }

	public static string BackendIdentifiersDonNotBeRetry() { }

	public static string BackendIdentifiersHasNotBeenUpdatedBecauseTrackingIsDisabled() { }

	public static string BackendIdentifiersRequestRetryAfter(long seconds) { }

	public static string BackendIdentifiersUnknownError() { }

	public static string CurrencyAccrualsTimerTick() { }

	public static string DefaultUserActivated() { }

	public static string EnoughEventsForDispatching() { }

	public static string InactiveUsersRemovedBecauseCountingTypeChanged() { }

	public static string InsertCurrencyAccrualsResource(long userId, EAccrualType type, string name, long amount, string source) { }

	public static string InsertLevelUpResource(long userId, ResourceType type, string name, long amount) { }

	public static string IsClearLaunchOfSdk() { }

	public static string LocationHasBeenCanceled(string name) { }

	public static string NetworkQueueIsStopped() { }

	public static string ReceivingOperationForUserBackendIdentifiersHasBeenCanceled(string guid) { }

	public static string ReceivingOperationForUserBackendIdentifiersHasBeenCompleted(string guid) { }

	public static string ReceivingOperationForUserBackendIdentifiersIsStarting(string guid) { }

	public static string RemoveInactiveUsers(String[] userIds) { }

	public static string RequestResponse(string url, string type, string headers, string encodedHeaders, string uuid, string content) { }

	public static string ResourceAggregationIs(bool value) { }

	public static string SdkConfigHasBeenReceived(string json) { }

	public static string SdkVersionUpdated() { }

	public static string StartActivity() { }

	public static string StopActivity() { }

	public static string SuccessfullyOpenedConnectionToDatabase(string databasePath) { }

	public static string TestString(string origin, string base64) { }

	public static string TryingToGetAnalyticsConfigurationFromServer() { }

	public static string TryingToGetAnalyticsConfigurationUsingDefaultAndRetryingAfter(long seconds) { }

	public static string TryingToLoadDatabase() { }

	public static string UpdateCurrencyAccrualsResource(long userId, EAccrualType type, string name, long amount, string source) { }

	public static string UpdatedBackendIdentifiersAre(string userId, long devtodevId, long crossPlatformDevtodevId, long devtodevIdTimestamp) { }

	public static string UpdateLevelUpResource(long userId, ResourceType type, string name, long amount) { }

	public static string UserEngagementWasNotGeneratedBecauseLengthIsZero() { }

}

