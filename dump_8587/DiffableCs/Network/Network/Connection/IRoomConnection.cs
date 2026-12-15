namespace Network.Connection;

public interface IRoomConnection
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

	public IAwaiter<Unit> Disconnect() { }

	public int get_IncomingDataTotal() { }

	public int get_Mtu() { }

	public int get_OutgoingDataTotal() { }

	public float get_PacketLoss() { }

	public int get_PacketsLost() { }

	public int get_PacketsSent() { }

	public int get_RoundTripTime() { }

	public IAwaiter<IEither`2<IValue, IValue>> SendMessage(IMessage message) { }

	public bool TryGetReceivedRequest(out ValueTuple<Byte[], Int64>& result) { }

	public void UnreliableSendMessage(IMessage message) { }

	public void Update() { }

}

