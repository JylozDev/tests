namespace Analytics.Providers;

public interface IFluentAnalyticsProvider : IDisposable
{

	public void Send(AnalyticsRequest request) { }

	public void SetUserId(string id) { }

}

