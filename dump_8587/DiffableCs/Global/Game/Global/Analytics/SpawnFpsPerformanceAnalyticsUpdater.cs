namespace Game.Global.Analytics;

public class SpawnFpsPerformanceAnalyticsUpdater : IUpdater
{
	private readonly IFluentAnalyticsProvider _analyticsProvider; //Field offset: 0x10
	private readonly PerformanceMonitoringModel _model; //Field offset: 0x18
	private readonly int _framesCountSendEvent; //Field offset: 0x20
	private readonly List<Single> _frames; //Field offset: 0x28
	private PerformanceMonitoringSceneInfo _lastScene; //Field offset: 0x30
	private bool _eventSent; //Field offset: 0x38

	public SpawnFpsPerformanceAnalyticsUpdater(IFluentAnalyticsProvider analyticsProvider, PerformanceMonitoringModel model, int framesCountSendEvent) { }

	private void SendEvent(Vector3 point) { }

	public override void Update() { }

}

