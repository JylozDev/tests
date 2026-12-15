namespace DevToDev.Core.External.Resources;

internal static class InfoLogs
{

	public static string ActivateProgressionEvent(string name) { }

	public static string ActivityHasBeenStarted() { }

	public static string ActivityHasBeenStopped() { }

	public static string AnalyticsSdkIsInitializing() { }

	public static string ApplicationVersionHasBeenChanged(string fromVersion, string toVersion) { }

	public static string CreateNewEvent(IEventEntity eventData) { }

	public static string FinishProgressionEvent(string name) { }

	public static string ReferrerHasBeenSent() { }

	public static string ReportHasBeenSent(string uuid) { }

	public static string SdkNotActiveBecauseTrackingIsDisable() { }

	public static string SendBufferedEventForUser(string userId) { }

	public static string SetLevelForUser(long level, string userId) { }

	public static string TrackingStatusIs(bool value) { }

	public static string TrackingStatusIsAlready(bool value) { }

	public static string TryingToSendReport(string uuid) { }

	public static string TutorialStepIsSaved(long step) { }

	public static string UserCardDataWasCleared() { }

	public static string UserCardNewValueForKeyWasIncremented(string key, T value) { }

	public static string UserCardPropertiesWereUnset(String[] keys) { }

	public static string UserCardValueForKeyWasSet(string key, T value) { }

	public static string UserDataUpdated(string userId, UserDataJson userDataJson) { }

	public static string UserHasBeenActivated(string userId) { }

	public static string UserHasBeenCreated(string userId) { }

	public static string UserIdChangedTo(string fromUserId, string toUserId) { }

	public static string UserIdRenamedTo(string fromUserId, string toUserId) { }

}

