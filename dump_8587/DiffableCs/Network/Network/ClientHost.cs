namespace Network;

public class ClientHost : IUpdater
{
	private readonly IHost _host; //Field offset: 0x10
	private readonly IRoomConnection _roomConnection; //Field offset: 0x18
	private readonly RoomConnectionInfo _connectionInfo; //Field offset: 0x20

	public ClientHost(IHost host, IRoomConnection roomConnection, RoomConnectionInfo connectionInfo) { }

	private void ProcessPacket(HostPacket packet) { }

	public bool Start(AddressFamily addressFamily) { }

	public void Stop() { }

	public override void Update() { }

}

