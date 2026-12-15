namespace Game.Global.Analytics;

public class AnalyticsProviders : IDisposable
{
	private const string _jsonMediaType = "application/json"; //Field offset: 0x0
	[CompilerGenerated]
	private readonly IFluentAnalyticsProvider <PerformanceProvider>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IFluentAnalyticsBatchProvider <PerformanceBatchProvider>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IFluentAnalyticsBatchProvider <GameBatchProvider>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IFluentAnalyticsBatchProvider <NetworkBatchProvider>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IFluentAnalyticsProvider <ClientEventsProvider>k__BackingField; //Field offset: 0x30

	public IFluentAnalyticsProvider ClientEventsProvider
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IFluentAnalyticsBatchProvider GameBatchProvider
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IFluentAnalyticsBatchProvider NetworkBatchProvider
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IFluentAnalyticsBatchProvider PerformanceBatchProvider
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IFluentAnalyticsProvider PerformanceProvider
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public AnalyticsProviders(INow now, IReadOnlyList<String> fluentAddresses, string fluentToken) { }

	public override void Dispose() { }

	[CompilerGenerated]
	public IFluentAnalyticsProvider get_ClientEventsProvider() { }

	[CompilerGenerated]
	public IFluentAnalyticsBatchProvider get_GameBatchProvider() { }

	[CompilerGenerated]
	public IFluentAnalyticsBatchProvider get_NetworkBatchProvider() { }

	[CompilerGenerated]
	public IFluentAnalyticsBatchProvider get_PerformanceBatchProvider() { }

	[CompilerGenerated]
	public IFluentAnalyticsProvider get_PerformanceProvider() { }

}

