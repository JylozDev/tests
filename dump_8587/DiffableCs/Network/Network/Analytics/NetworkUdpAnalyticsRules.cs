namespace Network.Analytics;

[Extension]
public static class NetworkUdpAnalyticsRules
{

	[Extension]
	public static void SendUdpErrorRequest(IFluentAnalyticsBatchProvider analyticsBatchProvider, string sessionId, string host, bool isProxy, string connectionId, string error) { }

	[Extension]
	public static void SendUdpRequest(IFluentAnalyticsBatchProvider analyticsBatchProvider, string sessionId, string host, bool isProxy, string connectionId) { }

}

