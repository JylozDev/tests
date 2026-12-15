namespace Framework.Network.Client.Host;

[NullableContext(1)]
public interface IHost
{

	public ITransportPeer Create() { }

	public bool Start(AddressFamily addressFamily) { }

	public void Stop() { }

	public bool TryGetPacket(out HostPacket packet) { }

}

