namespace Game.Global.Analytics;

public class AnalyticsGlobalModel
{
	private const int _sessionIdLength = 6; //Field offset: 0x0
	[CompilerGenerated]
	private readonly string <SessionId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IFluentAnalyticsProvider <PerformanceAnalyticsProvider>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IFluentAnalyticsBatchProvider <PerformanceBatchAnalyticsProvider>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IFluentAnalyticsBatchProvider <GameBatchAnalyticsProvider>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IFluentAnalyticsBatchProvider <NetworkBatchAnalyticsProvider>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IFluentAnalyticsProvider <ClientEventsProvider>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly HashSet<GameStartStep> <GameStartStepsSucceeded>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly HashSet<GameStartStep> <GameStartStepsFailed>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly BattleReplicationStatsModel <BattleReplicationStatsModel>k__BackingField; //Field offset: 0x50

	public BattleReplicationStatsModel BattleReplicationStatsModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IFluentAnalyticsProvider ClientEventsProvider
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IFluentAnalyticsBatchProvider GameBatchAnalyticsProvider
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HashSet<GameStartStep> GameStartStepsFailed
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HashSet<GameStartStep> GameStartStepsSucceeded
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IFluentAnalyticsBatchProvider NetworkBatchAnalyticsProvider
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IFluentAnalyticsProvider PerformanceAnalyticsProvider
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IFluentAnalyticsBatchProvider PerformanceBatchAnalyticsProvider
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string SessionId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public AnalyticsGlobalModel(AnalyticsProviders analyticsProviders) { }

	[CompilerGenerated]
	public BattleReplicationStatsModel get_BattleReplicationStatsModel() { }

	[CompilerGenerated]
	public IFluentAnalyticsProvider get_ClientEventsProvider() { }

	[CompilerGenerated]
	public IFluentAnalyticsBatchProvider get_GameBatchAnalyticsProvider() { }

	[CompilerGenerated]
	public HashSet<GameStartStep> get_GameStartStepsFailed() { }

	[CompilerGenerated]
	public HashSet<GameStartStep> get_GameStartStepsSucceeded() { }

	[CompilerGenerated]
	public IFluentAnalyticsBatchProvider get_NetworkBatchAnalyticsProvider() { }

	[CompilerGenerated]
	public IFluentAnalyticsProvider get_PerformanceAnalyticsProvider() { }

	[CompilerGenerated]
	public IFluentAnalyticsBatchProvider get_PerformanceBatchAnalyticsProvider() { }

	[CompilerGenerated]
	public string get_SessionId() { }

	public void SetUserId(string uid) { }

}

