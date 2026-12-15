namespace Game.Global.Analytics;

[Extension]
public static class GameAnalyticsRules
{

	[Extension]
	public static void SendFinalGameStartRequest(AnalyticsGlobalModel analyticsGlobalModel, GameStartStep step, string battleName) { }

	[Extension]
	public static void SendGameStartErrorRequest(AnalyticsGlobalModel analyticsGlobalModel, GameStartStep step) { }

	[Extension]
	public static void SendGameStartRequest(AnalyticsGlobalModel analyticsGlobalModel, GameStartStep step) { }

}

