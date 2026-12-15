namespace Framework.Network.Client.Host;

[NullableContext(1)]
public interface IBackgroundThreadHost
{

	public void Connect(IBackgroundThreadPeer peer, IPAddress address, int port, int startRtt, long ts) { }

	public void DisconnectNow(IBackgroundThreadPeer peer, Peer enetPeer, int reason, long ts) { }

}

