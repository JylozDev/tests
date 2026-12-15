namespace Framework.Network.Client.TransportPeer;

[Nullable(0)]
[NullableContext(1)]
public class EnetPeer : ITransportPeer, IBackgroundThreadPeer
{
	[NullableContext(0)]
	private sealed class ConnectCommand : ICommand, IDisposable
	{
		[Nullable(1)]
		private readonly EnetPeer _enetPeer; //Field offset: 0x10
		[Nullable(1)]
		private readonly IPAddress _address; //Field offset: 0x18
		private readonly int _port; //Field offset: 0x20
		private readonly int _startRtt; //Field offset: 0x24

		[NullableContext(1)]
		public ConnectCommand(EnetPeer enetPeer, IPAddress address, int port, int startRtt) { }

		public override void Dispose() { }

		public override void Execute(long ts) { }

	}

	[NullableContext(0)]
	private sealed class DisconnectCommand : ICommand, IDisposable
	{
		[Nullable(1)]
		private readonly EnetPeer _enetPeer; //Field offset: 0x10

		[NullableContext(1)]
		public DisconnectCommand(EnetPeer enetPeer) { }

		public override void Dispose() { }

		public override void Execute(long ts) { }

	}

	[NullableContext(0)]
	private sealed class DisconnectLaterCommand : ICommand, IDisposable
	{
		[Nullable(1)]
		private readonly EnetPeer _enetPeer; //Field offset: 0x10

		[NullableContext(1)]
		public DisconnectLaterCommand(EnetPeer enetPeer) { }

		public override void Dispose() { }

		public override void Execute(long ts) { }

	}

	[NullableContext(0)]
	private sealed class DisconnectNowCommand : ICommand, IDisposable
	{
		[Nullable(1)]
		private readonly EnetPeer _enetPeer; //Field offset: 0x10

		[NullableContext(1)]
		public DisconnectNowCommand(EnetPeer enetPeer) { }

		public override void Dispose() { }

		public override void Execute(long ts) { }

	}

	[NullableContext(0)]
	private sealed class SendCommand : ICommand, IDisposable
	{
		[Nullable(1)]
		private readonly EnetPeer _enetPeer; //Field offset: 0x10
		private readonly byte _channel; //Field offset: 0x18
		[Nullable(1)]
		private readonly IMemoryOwner<Byte> _payload; //Field offset: 0x20
		private readonly PacketFlags _flags; //Field offset: 0x28

		[NullableContext(1)]
		public SendCommand(EnetPeer enetPeer, byte channel, IMemoryOwner<Byte> payload, PacketFlags flags) { }

		public override void Dispose() { }

		public override void Execute(long ts) { }

	}

	private Nullable<Peer> _peer; //Field offset: 0x10
	private uint _packetLoss; //Field offset: 0x20
	private uint _mtu; //Field offset: 0x24
	private uint _roundTripTime; //Field offset: 0x28
	private long _statisticUpdateTs; //Field offset: 0x30
	private readonly StatisticParameter _packetsSent; //Field offset: 0x38
	private readonly StatisticParameter _packetsLost; //Field offset: 0x40
	private readonly StatisticParameter _incomingDataTotal; //Field offset: 0x48
	private readonly StatisticParameter _outgoingDataTotal; //Field offset: 0x50
	private readonly ConcurrentQueue<TransportPeerPacket> _packets; //Field offset: 0x58
	private readonly IBackgroundThreadHost _host; //Field offset: 0x60
	private readonly IQueueWriter<ICommand> _commands; //Field offset: 0x68
	private readonly int _statisticUpdateTime; //Field offset: 0x70

	public EnetPeer(IBackgroundThreadHost host, IQueueWriter<ICommand> commands, int statisticUpdateTime) { }

	public override void Connect(IPAddress address, int port, int startRtt) { }

	public override void Disconnect() { }

	public override void DisconnectLater() { }

	public override void DisconnectNow() { }

	private void EnqueueIncoming(TransportPeerPacket packet) { }

	private void EnqueueOutgoing(ICommand command) { }

	private override void Framework.Network.Client.TransportPeer.IBackgroundThreadPeer.ReceiveConnected(long ts, Peer peer) { }

	private override void Framework.Network.Client.TransportPeer.IBackgroundThreadPeer.ReceiveDisconnected(long ts, int reason) { }

	private override void Framework.Network.Client.TransportPeer.IBackgroundThreadPeer.ReceiveMessage(long ts, byte channel, IMemoryOwner<Byte> payload) { }

	private override void Framework.Network.Client.TransportPeer.IBackgroundThreadPeer.UpdateQuality() { }

	private override void Framework.Network.Client.TransportPeer.IBackgroundThreadPeer.UpdateStatistic(long ts) { }

	private void ReceiveDisconnected(int reason, long ts) { }

	public override void Send(byte channel, IMemoryOwner<Byte> payload) { }

	private void SendBuffer(byte channel, IMemoryOwner<Byte> payload, PacketFlags flags) { }

	public override bool TryGetPacket(out TransportPeerPacket packet) { }

	public override void UnreliableSend(byte channel, IMemoryOwner<Byte> payload) { }

}

