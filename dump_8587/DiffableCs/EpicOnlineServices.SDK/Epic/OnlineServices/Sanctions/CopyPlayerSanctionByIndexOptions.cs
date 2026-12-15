namespace Epic.OnlineServices.Sanctions;

public struct CopyPlayerSanctionByIndexOptions
{
	[CompilerGenerated]
	private ProductUserId <TargetUserId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private uint <SanctionIndex>k__BackingField; //Field offset: 0x8

	public uint SanctionIndex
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
	public uint get_SanctionIndex() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_TargetUserId() { }

	[CompilerGenerated]
	public void set_SanctionIndex(uint value) { }

	[CompilerGenerated]
	public void set_TargetUserId(ProductUserId value) { }

}

