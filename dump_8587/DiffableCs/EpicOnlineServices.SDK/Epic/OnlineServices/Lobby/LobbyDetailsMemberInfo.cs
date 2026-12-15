namespace Epic.OnlineServices.Lobby;

public struct LobbyDetailsMemberInfo
{
	[CompilerGenerated]
	private ProductUserId <UserId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private uint <Platform>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private bool <AllowsCrossplay>k__BackingField; //Field offset: 0xC

	public bool AllowsCrossplay
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public uint Platform
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ProductUserId UserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_AllowsCrossplay() { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_Platform() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_UserId() { }

	[CompilerGenerated]
	public void set_AllowsCrossplay(bool value) { }

	[CompilerGenerated]
	public void set_Platform(uint value) { }

	[CompilerGenerated]
	public void set_UserId(ProductUserId value) { }

}

