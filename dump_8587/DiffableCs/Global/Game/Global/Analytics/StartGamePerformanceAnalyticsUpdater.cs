namespace Game.Global.Analytics;

public class StartGamePerformanceAnalyticsUpdater : IUpdater
{
	private readonly IFluentAnalyticsProvider _analyticsProvider; //Field offset: 0x10
	private readonly PerformanceMonitoringModel _model; //Field offset: 0x18
	private bool _eventSent; //Field offset: 0x20

	public StartGamePerformanceAnalyticsUpdater(IFluentAnalyticsProvider analyticsProvider, PerformanceMonitoringModel model) { }

	private void SendEvent() { }

	public override void Update() { }

}

