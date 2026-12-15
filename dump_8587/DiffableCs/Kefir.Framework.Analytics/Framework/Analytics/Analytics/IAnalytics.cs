namespace Framework.Analytics.Analytics;

[NullableContext(1)]
public interface IAnalytics
{

	public void Send(T request) { }

}

