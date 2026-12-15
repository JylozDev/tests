namespace Epic.OnlineServices.Lobby;

public struct LobbyDetailsCopyMemberAttributeByKeyOptions
{
	[CompilerGenerated]
	private ProductUserId <TargetUserId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Utf8String <AttrKey>k__BackingField; //Field offset: 0x8

	public Utf8String AttrKey
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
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
	public Utf8String get_AttrKey() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_TargetUserId() { }

	[CompilerGenerated]
	public void set_AttrKey(Utf8String value) { }

	[CompilerGenerated]
	public void set_TargetUserId(ProductUserId value) { }

}

