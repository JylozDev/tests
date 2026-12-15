namespace Epic.OnlineServices.AntiCheatServer;

public struct BeginSessionOptions
{
	[CompilerGenerated]
	private uint <RegisterTimeoutSeconds>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Utf8String <ServerName>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private bool <EnableGameplayData>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ProductUserId <LocalUserId>k__BackingField; //Field offset: 0x18

	public bool EnableGameplayData
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ProductUserId LocalUserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public uint RegisterTimeoutSeconds
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 3
		[CompilerGenerated]
		 set { } //Length: 3
	}

	public Utf8String ServerName
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_EnableGameplayData() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_LocalUserId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_RegisterTimeoutSeconds() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_ServerName() { }

	[CompilerGenerated]
	public void set_EnableGameplayData(bool value) { }

	[CompilerGenerated]
	public void set_LocalUserId(ProductUserId value) { }

	[CompilerGenerated]
	public void set_RegisterTimeoutSeconds(uint value) { }

	[CompilerGenerated]
	public void set_ServerName(Utf8String value) { }

}

