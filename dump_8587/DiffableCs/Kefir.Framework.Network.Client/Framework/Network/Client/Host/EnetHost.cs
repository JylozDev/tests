namespace Framework.Network.Client.Host;

[Nullable(0)]
[NullableContext(1)]
public class EnetHost : IHost, IBackgroundThreadHost
{
	[NullableContext(0)]
	private sealed class StopCommand : ICommand, IDisposable
	{
		[Nullable(1)]
		private readonly EnetHost _host; //Field offset: 0x10

		[NullableContext(1)]
		public StopCommand(EnetHost host) { }

		public override void Dispose() { }

		public override void Execute(long ts) { }

	}

	private readonly HostPacket _stoppedPacket; //Field offset: 0x10
	[Nullable(2)]
	private Host _host; //Field offset: 0x18
	[Nullable(2)]
	private Thread _thread; //Field offset: 0x20
	private bool _isBackgroundThreadRunning; //Field offset: 0x28
	private readonly ConcurrentQueue<HostPacket> _incomingPackets; //Field offset: 0x30
	private readonly CommandQueue<ICommand> _commands; //Field offset: 0x38
	private readonly int _updateTime; //Field offset: 0x40
	private readonly int _timeoutMinimum; //Field offset: 0x44
	private readonly int _timeoutMaximum; //Field offset: 0x48
	private readonly int _throttleInterval; //Field offset: 0x4C
	private readonly int _pingInterval; //Field offset: 0x50
	private readonly int _receiveBufferSize; //Field offset: 0x54
	private readonly int _sendBufferSize; //Field offset: 0x58
	private readonly bool _isChecksumEnabled; //Field offset: 0x5C
	private readonly Compression _compression; //Field offset: 0x60
	private readonly bool _isStatisticEnabled; //Field offset: 0x68
	private readonly int _statisticUpdateTime; //Field offset: 0x6C
	private readonly INow _now; //Field offset: 0x70
	[Nullable(new IL2CPP_TYPE_U1[] {1, 2})]
	private readonly IBackgroundThreadPeer[] _peers; //Field offset: 0x78
	private int _peerCount; //Field offset: 0x80

	public EnetHost(int maxConnections, int updateTime, int timeoutMinimum, int timeoutMaximum, int throttleInterval, int pingInterval, int receiveBufferSize, int sendBufferSize, bool isChecksumEnabled, Compression compression, bool isStatisticEnabled, int statisticUpdateTime, INow now) { }

	private void BackgroundThread() { }

	private void Close(long ts, HostPacket packet) { }

	private void ConnectMessage(Event message, long ts) { }

	public override ITransportPeer Create() { }

	private void DisconnectMessage(Event message, long ts) { }

	private void EnqueueDisconnectAll(long ts) { }

	private void EnqueueIncoming(HostPacket packet) { }

	private void EnqueueOutgoing(ICommand command) { }

	private override void Framework.Network.Client.Host.IBackgroundThreadHost.Connect(IBackgroundThreadPeer peer, IPAddress address, int port, int startRtt, long ts) { }

	private override void Framework.Network.Client.Host.IBackgroundThreadHost.DisconnectNow(IBackgroundThreadPeer peer, Peer enetPeer, int reason, long ts) { }

	private void ReceiveMessage(Event message, long ts) { }

	public override bool Start(AddressFamily addressFamily) { }

	public override void Stop() { }

	public override bool TryGetPacket(out HostPacket packet) { }

}

