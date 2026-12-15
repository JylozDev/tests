namespace Framework.Network.Client.NetworkPeer;

[NullableContext(1)]
public interface INetworkPeer
{

	public int IncomingDataTotal
	{
		 get { } //Length: 0
	}

	public int Mtu
	{
		 get { } //Length: 0
	}

	public int OutgoingDataTotal
	{
		 get { } //Length: 0
	}

	public float PacketLoss
	{
		 get { } //Length: 0
	}

	public int PacketsLost
	{
		 get { } //Length: 0
	}

	public int PacketsSent
	{
		 get { } //Length: 0
	}

	public int RoundTripTime
	{
		 get { } //Length: 0
	}

	public IAwaiter<IEither`2<IValue, IValue>> Authorize(string destination, string peer, string token) { }

	public IAwaiter<IEither`2<Int32, Unit>> Connect(IPAddress address, int port, int startRtt) { }

	public void Disconnect() { }

	public void DisconnectLater() { }

	public void DisconnectNow() { }

	public int get_IncomingDataTotal() { }

	public int get_Mtu() { }

	public int get_OutgoingDataTotal() { }

	public float get_PacketLoss() { }

	public int get_PacketsLost() { }

	public int get_PacketsSent() { }

	public int get_RoundTripTime() { }

	public IAwaiter<IEither`2<IValue, IValue>> Request(IMemoryOwner<Byte> payload) { }

	public bool TryGetPacket(out NetworkPeerPacket packet) { }

	public void UnreliableRequest(IMemoryOwner<Byte> payload) { }

}

