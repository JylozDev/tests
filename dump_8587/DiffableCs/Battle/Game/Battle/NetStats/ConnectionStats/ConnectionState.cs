namespace Game.Battle.NetStats.ConnectionStats;

public enum ConnectionState : int
{
	Disconnected = 0,
	Connecting = 1,
	Authorizing = 2,
	Connected = 3,
}

