namespace Epic.OnlineServices.P2P;

internal struct SendPacketOptionsInternal : ISettable<SendPacketOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private IntPtr m_RemoteUserId; //Field offset: 0x10
	internal IntPtr m_SocketId; //Field offset: 0x18
	private byte m_Channel; //Field offset: 0x20
	private uint m_DataLengthBytes; //Field offset: 0x24
	private IntPtr m_Data; //Field offset: 0x28
	private int m_AllowDelayedDelivery; //Field offset: 0x30
	private PacketReliability m_Reliability; //Field offset: 0x34
	private int m_DisableAutoAcceptConnection; //Field offset: 0x38

	public bool AllowDelayedDelivery
	{
		 set { } //Length: 90
	}

	public byte Channel
	{
		 set { } //Length: 4
	}

	public ArraySegment<Byte> Data
	{
		 set { } //Length: 105
	}

	public bool DisableAutoAcceptConnection
	{
		 set { } //Length: 90
	}

	public ProductUserId LocalUserId
	{
		 set { } //Length: 90
	}

	public PacketReliability Reliability
	{
		 set { } //Length: 4
	}

	public ProductUserId RemoteUserId
	{
		 set { } //Length: 90
	}

	public override void Dispose() { }

	public override void Set(ref SendPacketOptions other) { }

	public void Set(ref Nullable<SendPacketOptions>& other) { }

	public void set_AllowDelayedDelivery(bool value) { }

	public void set_Channel(byte value) { }

	public void set_Data(ArraySegment<Byte> value) { }

	public void set_DisableAutoAcceptConnection(bool value) { }

	public void set_LocalUserId(ProductUserId value) { }

	public void set_Reliability(PacketReliability value) { }

	public void set_RemoteUserId(ProductUserId value) { }

}

