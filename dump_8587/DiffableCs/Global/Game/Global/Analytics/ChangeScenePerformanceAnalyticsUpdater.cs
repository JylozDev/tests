namespace Game.Global.Analytics;

public class ChangeScenePerformanceAnalyticsUpdater : IUpdater
{
	private readonly IFluentAnalyticsProvider _analyticsProvider; //Field offset: 0x10
	private readonly PerformanceMonitoringModel _model; //Field offset: 0x18
	private PerformanceMonitoringSceneInfo _lastScene; //Field offset: 0x20
	private PerformanceMonitoringSceneInfo _startedScene; //Field offset: 0x28

	public ChangeScenePerformanceAnalyticsUpdater(IFluentAnalyticsProvider analyticsProvider, PerformanceMonitoringModel model) { }

	private void SendEvent(string fromId, string toId, int loadTime) { }

	private void SendStartEvent(string fromId, string toId) { }

	public override void Update() { }

}

