namespace Framework.Network.Client.TransportPeer;

[NullableContext(1)]
public interface ITransportPeer
{

	public void Connect(IPAddress address, int port, int startRtt) { }

	public void Disconnect() { }

	public void DisconnectLater() { }

	public void DisconnectNow() { }

	public void Send(byte channel, IMemoryOwner<Byte> payload) { }

	public bool TryGetPacket(out TransportPeerPacket packet) { }

	public void UnreliableSend(byte channel, IMemoryOwner<Byte> payload) { }

}

