namespace Framework.Network.Client.TransportPeer;

[NullableContext(1)]
public interface IBackgroundThreadPeer
{

	public void ReceiveConnected(long ts, Peer peer) { }

	public void ReceiveDisconnected(long ts, int reason) { }

	public void ReceiveMessage(long ts, byte channel, IMemoryOwner<Byte> payload) { }

	public void UpdateQuality() { }

	public void UpdateStatistic(long ts) { }

}

