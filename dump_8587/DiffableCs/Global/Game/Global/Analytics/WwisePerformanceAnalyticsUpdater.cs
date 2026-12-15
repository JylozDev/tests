namespace Game.Global.Analytics;

public class WwisePerformanceAnalyticsUpdater : IUpdater
{
	private readonly PerformanceMonitoringModel _model; //Field offset: 0x10
	private readonly IFluentAnalyticsProvider _analyticsProvider; //Field offset: 0x18
	private readonly float _aggregateWindowSeconds; //Field offset: 0x20
	private readonly AkResourceMonitorDataSummary _summary; //Field offset: 0x28
	private PerformanceMonitoringSceneInfo _sceneInfo; //Field offset: 0x30
	private bool _isMonitoringStarted; //Field offset: 0x38
	private int _samples; //Field offset: 0x3C
	private float _totalTime; //Field offset: 0x40
	private float _sumTotalCpu; //Field offset: 0x44
	private float _maxTotalCpu; //Field offset: 0x48
	private float _sumPluginCpu; //Field offset: 0x4C
	private float _maxPluginCpu; //Field offset: 0x50
	private long _sumPhysicalVoices; //Field offset: 0x58
	private uint _maxPhysicalVoices; //Field offset: 0x60
	private long _sumVirtualVoices; //Field offset: 0x68
	private uint _maxVirtualVoices; //Field offset: 0x70
	private long _sumTotalVoices; //Field offset: 0x78
	private uint _maxTotalVoices; //Field offset: 0x80
	private long _sumActiveEvents; //Field offset: 0x88
	private uint _maxActiveEvents; //Field offset: 0x90

	public WwisePerformanceAnalyticsUpdater(PerformanceMonitoringModel model, IFluentAnalyticsProvider analyticsProvider, TimeSpan aggregateWindow) { }

	private void FlushEvent() { }

	private void ResetSummary() { }

	public override void Update() { }

	private void UpdateSummary() { }

}

