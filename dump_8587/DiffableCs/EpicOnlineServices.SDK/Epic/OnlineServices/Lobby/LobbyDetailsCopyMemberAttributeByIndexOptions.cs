namespace Epic.OnlineServices.Lobby;

public struct LobbyDetailsCopyMemberAttributeByIndexOptions
{
	[CompilerGenerated]
	private ProductUserId <TargetUserId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private uint <AttrIndex>k__BackingField; //Field offset: 0x8

	public uint AttrIndex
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
	public uint get_AttrIndex() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_TargetUserId() { }

	[CompilerGenerated]
	public void set_AttrIndex(uint value) { }

	[CompilerGenerated]
	public void set_TargetUserId(ProductUserId value) { }

}

