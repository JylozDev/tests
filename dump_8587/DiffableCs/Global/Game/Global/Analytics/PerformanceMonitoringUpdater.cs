namespace Game.Global.Analytics;

public class PerformanceMonitoringUpdater : IUpdater
{
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly ConnectionState _connectionState; //Field offset: 0x18
	private readonly LoadingModel _loadingModel; //Field offset: 0x20
	private readonly IFluentAnalyticsBatchProvider _batchAnalyticsProvider; //Field offset: 0x28
	private readonly PerformanceMonitoringModel _model; //Field offset: 0x30
	private readonly IUpdater[] _updaters; //Field offset: 0x38
	private string _uid; //Field offset: 0x40

	public PerformanceMonitoringUpdater(GlobalModel globalModel, ConnectionState connectionState, IRoomConnections roomConnections, INow now) { }

	private PerformanceMonitoringSceneInfo CreateSceneInfo(ILoadScreen screen) { }

	private string GetSceneId(ILoadScreen screen) { }

	private void SetSceneInfoLeaving() { }

	private void SetSceneInfoLoaded() { }

	public override void Update() { }

	private void UpdateSceneModel() { }

}

