namespace Analytics.Providers;

public interface IAnalyticsProvider : IDisposable
{

	public void Send(IAnalyticsRequest request) { }

	public void SetUserId(string id) { }

}

