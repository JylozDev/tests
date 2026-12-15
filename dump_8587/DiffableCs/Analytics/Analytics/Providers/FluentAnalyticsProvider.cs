namespace Analytics.Providers;

public class FluentAnalyticsProvider : IFluentAnalyticsProvider, IDisposable
{
	private readonly ISink _sink; //Field offset: 0x10
	private readonly INow _now; //Field offset: 0x18
	private readonly string _platform; //Field offset: 0x20
	private readonly string _version; //Field offset: 0x28
	private string _uid; //Field offset: 0x30

	public FluentAnalyticsProvider(ISink sink, INow now) { }

	public override void Dispose() { }

	public override void Send(AnalyticsRequest request) { }

	public override void SetUserId(string id) { }

}

