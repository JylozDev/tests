namespace Game.Global.Analytics;

public class BattleReplicationAnalyticsUpdater : IUpdater
{
	private const float _millisecondsInSecond = 1000; //Field offset: 0x0
	private readonly IFluentAnalyticsProvider _analyticsProvider; //Field offset: 0x10
	private readonly PerformanceMonitoringModel _model; //Field offset: 0x18
	private readonly BattleReplicationStatsModel _statsModel; //Field offset: 0x20
	private readonly UserRegionModel _userRegionModel; //Field offset: 0x28
	private readonly INow _now; //Field offset: 0x30
	private readonly RoomConnectionInfo _connectionInfo; //Field offset: 0x38
	private bool _isInBattle; //Field offset: 0x40
	private bool _wasConnected; //Field offset: 0x41
	private long _battleStartTs; //Field offset: 0x48
	private string _location; //Field offset: 0x50
	private int _startWholes; //Field offset: 0x58
	private int _startDataStalls; //Field offset: 0x5C
	private long _startDataStallsMs; //Field offset: 0x60

	public BattleReplicationAnalyticsUpdater(IFluentAnalyticsProvider analyticsProvider, PerformanceMonitoringModel model, BattleReplicationStatsModel statsModel, UserRegionModel userRegionModel, INow now, RoomConnectionInfo connectionInfo) { }

	private bool IsDisconnectedByNetwork() { }

	private void SendBattle(long now) { }

	private void SendDisconnect(long now) { }

	private void StartBattle(long now) { }

	public override void Update() { }

	private void UpdateBattle(long now) { }

	private void UpdateDisconnect(long now) { }

	private void UpdateLocation() { }

}

