namespace Game.Network;

public class ReplacedConnectionUpdater : IUpdater
{
	private readonly ConnectionState _connectionState; //Field offset: 0x10
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Info", "Connection"})]
	private readonly ValueTuple<RoomConnectionInfo, IRoomConnection>[] _connections; //Field offset: 0x18
	private readonly ReconnectDialogModel _reconnectDialogModel; //Field offset: 0x20
	private readonly LocalizedString _description; //Field offset: 0x28
	private bool _wasReplaced; //Field offset: 0x30

	public ReplacedConnectionUpdater(ConnectionState connectionState, IRoomConnections roomConnections, ReconnectDialogModel reconnectDialogModel, LocalizedString description) { }

	public override void Update() { }

}

