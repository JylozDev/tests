namespace Epic.OnlineServices.P2P;

public struct GetNextReceivedPacketSizeOptions
{
	internal Byte[] m_RequestedChannel; //Field offset: 0x0
	[CompilerGenerated]
	private ProductUserId <LocalUserId>k__BackingField; //Field offset: 0x8

	public ProductUserId LocalUserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Nullable<Byte> RequestedChannel
	{
		 get { } //Length: 104
		 set { } //Length: 185
	}

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_LocalUserId() { }

	public Nullable<Byte> get_RequestedChannel() { }

	[CompilerGenerated]
	public void set_LocalUserId(ProductUserId value) { }

	public void set_RequestedChannel(Nullable<Byte> value) { }

}

