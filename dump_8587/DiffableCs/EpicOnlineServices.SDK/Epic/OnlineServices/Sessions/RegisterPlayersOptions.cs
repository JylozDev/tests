namespace Epic.OnlineServices.Sessions;

public struct RegisterPlayersOptions
{
	[CompilerGenerated]
	private Utf8String <SessionName>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private ProductUserId[] <PlayersToRegister>k__BackingField; //Field offset: 0x8

	public ProductUserId[] PlayersToRegister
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
	public ProductUserId[] get_PlayersToRegister() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_SessionName() { }

	[CompilerGenerated]
	public void set_PlayersToRegister(ProductUserId[] value) { }

	[CompilerGenerated]
	public void set_SessionName(Utf8String value) { }

}

