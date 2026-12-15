namespace Epic.OnlineServices.Sessions;

public struct UnregisterPlayersOptions
{
	[CompilerGenerated]
	private Utf8String <SessionName>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private ProductUserId[] <PlayersToUnregister>k__BackingField; //Field offset: 0x8

	public ProductUserId[] PlayersToUnregister
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Utf8String SessionName
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId[] get_PlayersToUnregister() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_SessionName() { }

	[CompilerGenerated]
	public void set_PlayersToUnregister(ProductUserId[] value) { }

	[CompilerGenerated]
	public void set_SessionName(Utf8String value) { }

}

