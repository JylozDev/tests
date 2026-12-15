namespace Framework.ENetCS.Managed;

public sealed class Host : IDisposable
{
	private ENetHost* _host; //Field offset: 0x10

	public uint ConnectedPeers
	{
		 get { } //Length: 209
	}

	public int LastSocketError
	{
		 get { } //Length: 200
	}

	public uint Mtu
	{
		 get { } //Length: 200
	}

	public uint ServiceTime
	{
		 get { } //Length: 200
	}

	public uint TotalQueued
	{
		 get { } //Length: 200
	}

	public uint TotalReceivedData
	{
		 get { } //Length: 200
	}

	public uint TotalReceivedPackets
	{
		 get { } //Length: 200
	}

	public uint TotalSentData
	{
		 get { } //Length: 200
	}

	public uint TotalSentPackets
	{
		 get { } //Length: 200
	}

	public Host() { }

	private static void CheckChannelLimit(int channelLimit) { }

	private void CheckCreated() { }

	public int CheckEvents(out Event event) { }

	public void Checksum(bool enabled) { }

	public void Compress(ENetCompressor compressor) { }

	public void CompressWithRangeCoder() { }

	[NullableContext(1)]
	public Peer Connect(IPEndPoint endpoint, int channelLimit, uint data) { }

	[NullableContext(2)]
	public void Create(IPEndPoint endpoint, AddressFamily addressFamily, int peerLimit, int channelLimit, uint incomingBandwidth, uint outgoingBandwidth, int receiveBufferSize, int sendBufferSize) { }

	private void Destroy() { }

	public override void Dispose() { }

	public void DoNotCompress() { }

	protected virtual void Finalize() { }

	public uint get_ConnectedPeers() { }

	public int get_LastSocketError() { }

	public uint get_Mtu() { }

	public uint get_ServiceTime() { }

	public uint get_TotalQueued() { }

	public uint get_TotalReceivedData() { }

	public uint get_TotalReceivedPackets() { }

	public uint get_TotalSentData() { }

	public uint get_TotalSentPackets() { }

	private static ENetHost* HostCreate(IPEndPoint endpoint, AddressFamily addressFamily, int peerLimit, int channelLimit, uint incomingBandwidth, uint outgoingBandwidth, int receiveBufferSize, int sendBufferSize) { }

	public void ResetTotalReceivedData() { }

	public void ResetTotalReceivedPackets() { }

	public void ResetTotalSentData() { }

	public void ResetTotalSentPackets() { }

	public int Service(int timeout) { }

	[NullableContext(1)]
	private static ENetAddress ToNative(IPEndPoint endpoint) { }

}

