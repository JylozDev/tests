namespace Game.Network;

public class ConnectionLostUpdater : IUpdater
{
	private const long MaxDisconnectTime = 180000; //Field offset: 0x0
	private readonly ConnectionState _connectionState; //Field offset: 0x10
	private readonly INow _now; //Field offset: 0x18
	private readonly GameErrorHandler _gameErrorHandler; //Field offset: 0x20
	private bool _isConnected; //Field offset: 0x28
	private bool _isConnectionLost; //Field offset: 0x29
	private long _startTs; //Field offset: 0x30

	public ConnectionLostUpdater(ConnectionState connectionState, GameErrorHandler gameErrorHandler, INow now) { }

	public override void Update() { }

}

