namespace Analytics.Providers;

public interface IFluentAnalyticsBatchProvider : IFluentAnalyticsProvider, IDisposable
{

	public bool HasFullBatch
	{
		 get { } //Length: 0
	}

	public bool HasPendingRequests
	{
		 get { } //Length: 0
	}

	public int PendingRequestsCount
	{
		 get { } //Length: 0
	}

	public bool get_HasFullBatch() { }

	public bool get_HasPendingRequests() { }

	public int get_PendingRequestsCount() { }

	public void SendBatch() { }

}

