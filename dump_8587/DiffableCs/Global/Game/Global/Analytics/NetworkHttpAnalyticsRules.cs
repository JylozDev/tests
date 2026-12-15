namespace Game.Global.Analytics;

[Extension]
public static class NetworkHttpAnalyticsRules
{

	[Extension]
	public static void SendHttpErrorRequest(AnalyticsGlobalModel analyticsGlobalModel, StartGameError startGameError, string connectionId) { }

	[Extension]
	public static void SendHttpErrorRequest(AnalyticsGlobalModel analyticsGlobalModel, HttpFail fail, string connectionId) { }

	[Extension]
	public static void SendHttpRequest(AnalyticsGlobalModel analyticsGlobalModel, string url, string connectionId) { }

}

