namespace Epic.OnlineServices.P2P;

public struct ReceivePacketOptions
{
	internal Byte[] m_RequestedChannel; //Field offset: 0x0
	[CompilerGenerated]
	private ProductUserId <LocalUserId>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private uint <MaxDataSizeBytes>k__BackingField; //Field offset: 0x10

	public ProductUserId LocalUserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public uint MaxDataSizeBytes
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Nullable<Byte> RequestedChannel
	{
		 get { } //Length: 104
		 set { } //Length: 185
	}

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_LocalUserId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_MaxDataSizeBytes() { }

	public Nullable<Byte> get_RequestedChannel() { }

	[CompilerGenerated]
	public void set_LocalUserId(ProductUserId value) { }

	[CompilerGenerated]
	public void set_MaxDataSizeBytes(uint value) { }

	public void set_RequestedChannel(Nullable<Byte> value) { }

}

