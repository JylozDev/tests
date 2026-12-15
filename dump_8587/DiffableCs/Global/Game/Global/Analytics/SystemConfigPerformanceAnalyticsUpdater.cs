namespace Game.Global.Analytics;

public class SystemConfigPerformanceAnalyticsUpdater : IUpdater
{
	private readonly IFluentAnalyticsProvider _analyticsProvider; //Field offset: 0x10
	private readonly ConnectionState _connectionState; //Field offset: 0x18
	private readonly EosGlobalModel _eosGlobalModel; //Field offset: 0x20
	private string _uid; //Field offset: 0x28

	public SystemConfigPerformanceAnalyticsUpdater(IFluentAnalyticsProvider analyticsProvider, ConnectionState connectionState, EosGlobalModel eosGlobalModel) { }

	private void SendEvent() { }

	public override void Update() { }

}

