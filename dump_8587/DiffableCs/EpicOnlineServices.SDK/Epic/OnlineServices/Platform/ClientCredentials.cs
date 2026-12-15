namespace Epic.OnlineServices.Platform;

public struct ClientCredentials
{
	[CompilerGenerated]
	private Utf8String <ClientId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Utf8String <ClientSecret>k__BackingField; //Field offset: 0x8

	public Utf8String ClientId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Utf8String ClientSecret
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_ClientId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_ClientSecret() { }

	[CompilerGenerated]
	public void set_ClientId(Utf8String value) { }

	[CompilerGenerated]
	public void set_ClientSecret(Utf8String value) { }

}

