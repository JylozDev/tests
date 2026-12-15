namespace Epic.OnlineServices.RTCAdmin;

public struct CopyUserTokenByUserIdOptions
{
	[CompilerGenerated]
	private ProductUserId <TargetUserId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private uint <QueryId>k__BackingField; //Field offset: 0x8

	public uint QueryId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ProductUserId TargetUserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_QueryId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_TargetUserId() { }

	[CompilerGenerated]
	public void set_QueryId(uint value) { }

	[CompilerGenerated]
	public void set_TargetUserId(ProductUserId value) { }

}

