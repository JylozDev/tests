namespace Analytics.Providers;

public class EmptyAnalyticsProvider : IAnalyticsProvider, IDisposable, IFluentAnalyticsBatchProvider, IFluentAnalyticsProvider
{

	public override bool HasFullBatch
	{
		 get { } //Length: 3
	}

	public override bool HasPendingRequests
	{
		 get { } //Length: 3
	}

	public override int PendingRequestsCount
	{
		 get { } //Length: 3
	}

	public EmptyAnalyticsProvider() { }

	public override void Dispose() { }

	public override bool get_HasFullBatch() { }

	public override bool get_HasPendingRequests() { }

	public override int get_PendingRequestsCount() { }

	public override void Send(IAnalyticsRequest request) { }

	public override void Send(AnalyticsRequest request) { }

	public override void SendBatch() { }

	public override void SetUserId(string id) { }

}

