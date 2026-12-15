namespace Framework.ENetCS.Managed;

[IsReadOnly]
public struct Peer
{
	private readonly ENetPeer* _peer; //Field offset: 0x0

	public uint ConnectId
	{
		 get { } //Length: 25
	}

	public uint IncomingDataTotal
	{
		 get { } //Length: 25
	}

	public ushort IncomingId
	{
		 get { } //Length: 26
	}

	public uint LastRoundTripTime
	{
		 get { } //Length: 28
		 set { } //Length: 28
	}

	public uint LowestRoundTripTime
	{
		 get { } //Length: 28
		 set { } //Length: 28
	}

	public uint Mtu
	{
		 get { } //Length: 28
	}

	public ENetPeer* NativeData
	{
		 get { } //Length: 4
	}

	public uint OutgoingDataTotal
	{
		 get { } //Length: 25
	}

	public uint PacketLoss
	{
		 get { } //Length: 28
	}

	public uint PacketsLost
	{
		 get { } //Length: 28
	}

	public uint PacketsSent
	{
		 get { } //Length: 28
	}

	public uint RoundTripTime
	{
		 get { } //Length: 28
		 set { } //Length: 28
	}

	public PeerState State
	{
		 get { } //Length: 19
	}

	public IntPtr UserData
	{
		 get { } //Length: 104
		 set { } //Length: 104
	}

	public Peer(ENetPeer* peer) { }

	private void CheckCreated() { }

	public void ConfigureThrottle(uint interval, uint acceleration, uint deceleration) { }

	public void Disconnect(uint data) { }

	public void DisconnectLater(uint data) { }

	public void DisconnectNow(uint data) { }

	public uint get_ConnectId() { }

	public uint get_IncomingDataTotal() { }

	public ushort get_IncomingId() { }

	public uint get_LastRoundTripTime() { }

	public uint get_LowestRoundTripTime() { }

	public uint get_Mtu() { }

	public ENetPeer* get_NativeData() { }

	public uint get_OutgoingDataTotal() { }

	public uint get_PacketLoss() { }

	public uint get_PacketsLost() { }

	public uint get_PacketsSent() { }

	public uint get_RoundTripTime() { }

	public PeerState get_State() { }

	public IntPtr get_UserData() { }

	[NullableContext(1)]
	public IPEndPoint GetRemoteEndPoint() { }

	public bool Send(byte channelId, ReadOnlySpan<Byte> data, PacketFlags flags) { }

	public void set_LastRoundTripTime(uint value) { }

	public void set_LowestRoundTripTime(uint value) { }

	public void set_RoundTripTime(uint value) { }

	public void set_UserData(IntPtr value) { }

	public void SetPingInterval(uint pingInterval) { }

	public void SetTimeout(uint timeoutLimit, uint timeoutMinimum, uint timeoutMaximum) { }

}

