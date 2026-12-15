namespace Game.Global.Analytics;

public class SpawnMemoryPerformanceAnalyticsUpdater : IUpdater
{
	private readonly IFluentAnalyticsProvider _analyticsProvider; //Field offset: 0x10
	private readonly PerformanceMonitoringModel _model; //Field offset: 0x18
	private readonly int _framesCountSendEvent; //Field offset: 0x20
	private PerformanceMonitoringSceneInfo _lastScene; //Field offset: 0x28
	private bool _eventSent; //Field offset: 0x30
	private int _framesCounter; //Field offset: 0x34
	private ProfilerRecorder _totalMemoryRecorder; //Field offset: 0x38

	public SpawnMemoryPerformanceAnalyticsUpdater(IFluentAnalyticsProvider analyticsProvider, PerformanceMonitoringModel model, int framesCountSendEvent) { }

	private void SendEvent() { }

	public override void Update() { }

}

