namespace Framework.Network.Client.NetworkPeer;

[Nullable(0)]
[NullableContext(1)]
public class NetworkPeer : INetworkPeer
{
	private const byte _reliableChannel = 0; //Field offset: 0x0
	private const byte _unreliableChannel = 1; //Field offset: 0x0
	private readonly IValue _timeoutMessage; //Field offset: 0x10
	private readonly IValue _disconnectMessage; //Field offset: 0x18
	private int _count; //Field offset: 0x20
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 0, 1, 1, 1, 1})]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"TimeoutAt", "Deferred", "Id"})]
	private readonly Dictionary<Int32, LinkedListNode`1<ValueTuple`3<Int64, IDeferred`1<IEither`2<IValue, IValue>>, Int32>>> _requests; //Field offset: 0x28
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1, 1, 1})]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"TimeoutAt", "Deferred", "Id"})]
	private readonly LinkedList<ValueTuple`3<Int64, IDeferred`1<IEither`2<IValue, IValue>>, Int32>> _sent; //Field offset: 0x30
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private IDeferred<IEither`2<Int32, Unit>> _connectDeferred; //Field offset: 0x38
	private readonly ITransportPeer _peer; //Field offset: 0x40
	private readonly INetworkProtocol _protocol; //Field offset: 0x48
	private readonly IFormat _format; //Field offset: 0x50
	private readonly INow _now; //Field offset: 0x58
	private readonly int _timeout; //Field offset: 0x60
	[CompilerGenerated]
	private int <RoundTripTime>k__BackingField; //Field offset: 0x64
	[CompilerGenerated]
	private float <PacketLoss>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private int <Mtu>k__BackingField; //Field offset: 0x6C
	[CompilerGenerated]
	private int <PacketsSent>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private int <PacketsLost>k__BackingField; //Field offset: 0x74
	[CompilerGenerated]
	private int <IncomingDataTotal>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private int <OutgoingDataTotal>k__BackingField; //Field offset: 0x7C

	public private override int IncomingDataTotal
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private override int Mtu
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private override int OutgoingDataTotal
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private override float PacketLoss
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private override int PacketsLost
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private override int PacketsSent
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private override int RoundTripTime
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public NetworkPeer(ITransportPeer peer, INetworkProtocol protocol, IFormat format, INow now, int timeout) { }

	public override IAwaiter<IEither`2<IValue, IValue>> Authorize(string destination, string peer, string token) { }

	private void Clear() { }

	private void CompleteConnection(IEither<Int32, Unit> either) { }

	public override IAwaiter<IEither`2<Int32, Unit>> Connect(IPAddress address, int port, int startRtt) { }

	[NullableContext(0)]
	private IValue Decode(ReadOnlySpan<Byte> span) { }

	public override void Disconnect() { }

	public override void DisconnectLater() { }

	public override void DisconnectNow() { }

	private void Fail(LinkedListNode<ValueTuple`3<Int64, IDeferred`1<IEither`2<IValue, IValue>>, Int32>> node, ValueTuple<Int64, IDeferred`1<IEither`2<IValue, IValue>>, Int32> pendingRequest, IValue message) { }

	[CompilerGenerated]
	public override int get_IncomingDataTotal() { }

	[CompilerGenerated]
	public override int get_Mtu() { }

	[CompilerGenerated]
	public override int get_OutgoingDataTotal() { }

	[CompilerGenerated]
	public override float get_PacketLoss() { }

	[CompilerGenerated]
	public override int get_PacketsLost() { }

	[CompilerGenerated]
	public override int get_PacketsSent() { }

	[CompilerGenerated]
	public override int get_RoundTripTime() { }

	private void ReceiveAck(int id, IMemoryOwner<Byte> memoryOwner) { }

	private void ReceiveFail(int id, IMemoryOwner<Byte> memoryOwner) { }

	private void ReceiveTimeouts() { }

	private void ReliableSend(IMemoryOwner<Byte> payload) { }

	public override IAwaiter<IEither`2<IValue, IValue>> Request(IMemoryOwner<Byte> payload) { }

	private IAwaiter<IEither`2<IValue, IValue>> SendRequest(int id, IMemoryOwner<Byte> payload) { }

	[CompilerGenerated]
	private void set_IncomingDataTotal(int value) { }

	[CompilerGenerated]
	private void set_Mtu(int value) { }

	[CompilerGenerated]
	private void set_OutgoingDataTotal(int value) { }

	[CompilerGenerated]
	private void set_PacketLoss(float value) { }

	[CompilerGenerated]
	private void set_PacketsLost(int value) { }

	[CompilerGenerated]
	private void set_PacketsSent(int value) { }

	[CompilerGenerated]
	private void set_RoundTripTime(int value) { }

	public override bool TryGetPacket(out NetworkPeerPacket outPacket) { }

	private bool TryGetPacket(TransportPeerPacket inPacket, out NetworkPeerPacket outPacket) { }

	private bool TryGetReceivedPacket(IMemoryOwner<Byte> packet, long ts, out NetworkPeerPacket networkPacket) { }

	public override void UnreliableRequest(IMemoryOwner<Byte> payload) { }

	private void UnreliableSend(IMemoryOwner<Byte> payload) { }

}

