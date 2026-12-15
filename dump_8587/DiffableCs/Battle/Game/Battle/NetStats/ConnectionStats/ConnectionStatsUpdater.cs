namespace Game.Battle.NetStats.ConnectionStats;

public class ConnectionStatsUpdater : IUpdater
{
	private readonly ConnectionStatsModel _model; //Field offset: 0x10
	private readonly RoomConnectionInfo _connectionInfo; //Field offset: 0x18

	public ConnectionStatsUpdater(ConnectionStatsModel model, RoomConnectionInfo connectionInfo) { }

	private ConnectionState GetState() { }

	public override void Update() { }

}

