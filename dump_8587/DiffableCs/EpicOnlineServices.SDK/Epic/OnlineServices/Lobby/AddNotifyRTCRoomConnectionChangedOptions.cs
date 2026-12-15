namespace Epic.OnlineServices.Lobby;

public struct AddNotifyRTCRoomConnectionChangedOptions
{
	[CompilerGenerated]
	private Utf8String <LobbyId_DEPRECATED>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private ProductUserId <LocalUserId_DEPRECATED>k__BackingField; //Field offset: 0x8

	public Utf8String LobbyId_DEPRECATED
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public ProductUserId LocalUserId_DEPRECATED
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_LobbyId_DEPRECATED() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_LocalUserId_DEPRECATED() { }

	[CompilerGenerated]
	public void set_LobbyId_DEPRECATED(Utf8String value) { }

	[CompilerGenerated]
	public void set_LocalUserId_DEPRECATED(ProductUserId value) { }

}

