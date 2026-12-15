namespace Game.Global.Analytics;

public class NetworkPerformanceAnalyticsUpdater : IUpdater
{
	private static readonly Single[] _rttPercentiles; //Field offset: 0x0
	private readonly IFluentAnalyticsProvider _analyticsProvider; //Field offset: 0x10
	private readonly PerformanceMonitoringModel _model; //Field offset: 0x18
	private readonly UserRegionModel _userRegionModel; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28
	private readonly IRoomConnection _connection; //Field offset: 0x30
	private readonly RoomConnectionInfo _connectionInfo; //Field offset: 0x38
	private readonly long _aggregateWindow; //Field offset: 0x40
	private readonly long _sampleInterval; //Field offset: 0x48
	private readonly List<Int32> _rttSamples; //Field offset: 0x50
	private bool _isConnected; //Field offset: 0x58
	private long _windowStartTs; //Field offset: 0x60
	private long _nextSampleTs; //Field offset: 0x68
	private string _location; //Field offset: 0x70
	private int _startPacketsSent; //Field offset: 0x78
	private int _startPacketsLost; //Field offset: 0x7C

	private static NetworkPerformanceAnalyticsUpdater() { }

	public NetworkPerformanceAnalyticsUpdater(IFluentAnalyticsProvider analyticsProvider, PerformanceMonitoringModel model, UserRegionModel userRegionModel, INow now, IRoomConnection connection, RoomConnectionInfo connectionInfo, TimeSpan aggregateWindow, TimeSpan sampleInterval) { }

	private void Reset(long now) { }

	private void SendEvent() { }

	public override void Update() { }

}

