namespace Game.Global.Analytics;

public class LocationFpsPerformanceAnalyticsUpdater : IUpdater
{
	private readonly IFluentAnalyticsProvider _analyticsProvider; //Field offset: 0x10
	private readonly PerformanceMonitoringModel _model; //Field offset: 0x18
	private readonly float _aggregateWindowSeconds; //Field offset: 0x20
	private PerformanceMonitoringSceneInfo _lastScene; //Field offset: 0x28
	private int _totalFrames; //Field offset: 0x30
	private float _totalTime; //Field offset: 0x34

	public LocationFpsPerformanceAnalyticsUpdater(IFluentAnalyticsProvider analyticsProvider, PerformanceMonitoringModel model, TimeSpan aggregateWindow) { }

	private void Reset() { }

	private void SendEvent(Vector3 point) { }

	public override void Update() { }

}

