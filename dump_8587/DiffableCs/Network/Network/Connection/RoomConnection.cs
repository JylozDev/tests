namespace Network.Connection;

public class RoomConnection : IPeerConnection, IRoomConnection
{
	[CompilerGenerated]
	private struct <SendMessage>d__8 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<IValue, IValue>> <>t__builder; //Field offset: 0x8
		public RoomConnection <>4__this; //Field offset: 0x10
		public IMessage message; //Field offset: 0x18
		private object <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private static readonly IValue _error; //Field offset: 0x0
	private readonly INetworkPeer _peer; //Field offset: 0x10
	private readonly RoomConnectionInfo _connectionInfo; //Field offset: 0x18
	private readonly ConnectionState _connectionState; //Field offset: 0x20
	private readonly IMessageEncoder _messageEncoder; //Field offset: 0x28
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"bytes", "ts"})]
	private readonly Queue<ValueTuple`2<Byte[], Int64>> _receivedRequests; //Field offset: 0x30
	private Awaiter<Unit> _disconnectDeferred; //Field offset: 0x38

	public override int IncomingDataTotal
	{
		 get { } //Length: 73
	}

	public override int Mtu
	{
		 get { } //Length: 73
	}

	public override int OutgoingDataTotal
	{
		 get { } //Length: 73
	}

	public override float PacketLoss
	{
		 get { } //Length: 188
	}

	public override int PacketsLost
	{
		 get { } //Length: 73
	}

	public override int PacketsSent
	{
		 get { } //Length: 73
	}

	public override int RoundTripTime
	{
		 get { } //Length: 70
	}

	private static RoomConnection() { }

	public RoomConnection(INetworkPeer peer, RoomConnectionInfo connectionInfo, ConnectionState connectionState, IMessageEncoder messageEncoder) { }

	public override IAwaiter<Unit> Disconnect() { }

	public override int get_IncomingDataTotal() { }

	public override int get_Mtu() { }

	public override int get_OutgoingDataTotal() { }

	public override float get_PacketLoss() { }

	public override int get_PacketsLost() { }

	public override int get_PacketsSent() { }

	public override int get_RoundTripTime() { }

	private void HandleLeftResponse(IMessage message, IEither<IValue, IValue> response) { }

	private override IAwaiter<IEither`2<IValue, IValue>> Network.Connection.IPeerConnection.Authorize(string destination, string peer, string token) { }

	private override IAwaiter<IEither`2<Int32, Unit>> Network.Connection.IPeerConnection.Connect(IPAddress address, int port, int rtt) { }

	private void ProcessPackets() { }

	private void SaveDroppedRequestsBySecurityViolation() { }

	[AsyncStateMachine(typeof(<SendMessage>d__8))]
	public override IAwaiter<IEither`2<IValue, IValue>> SendMessage(IMessage message) { }

	public override bool TryGetReceivedRequest(out ValueTuple<Byte[], Int64>& result) { }

	private bool TryParseLeftResponse(IValue response, out string stringResponse) { }

	public override void UnreliableSendMessage(IMessage message) { }

	public override void Update() { }

}

