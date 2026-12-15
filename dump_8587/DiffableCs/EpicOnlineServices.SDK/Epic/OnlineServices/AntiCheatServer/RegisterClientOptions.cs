namespace Epic.OnlineServices.AntiCheatServer;

public struct RegisterClientOptions
{
	[CompilerGenerated]
	private IntPtr <ClientHandle>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private AntiCheatCommonClientType <ClientType>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private AntiCheatCommonClientPlatform <ClientPlatform>k__BackingField; //Field offset: 0xC
	[CompilerGenerated]
	private Utf8String <AccountId_DEPRECATED>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Utf8String <IpAddress>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private ProductUserId <UserId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private AntiCheatCommonClientSystemConfig <RequiredSystemConfig>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private int <Reserved02>k__BackingField; //Field offset: 0x2C

	public Utf8String AccountId_DEPRECATED
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IntPtr ClientHandle
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public AntiCheatCommonClientPlatform ClientPlatform
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public AntiCheatCommonClientType ClientType
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Utf8String IpAddress
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public AntiCheatCommonClientSystemConfig RequiredSystemConfig
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int Reserved02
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
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_AccountId_DEPRECATED() { }

	[CompilerGenerated]
	[IsReadOnly]
	public IntPtr get_ClientHandle() { }

	[CompilerGenerated]
	[IsReadOnly]
	public AntiCheatCommonClientPlatform get_ClientPlatform() { }

	[CompilerGenerated]
	[IsReadOnly]
	public AntiCheatCommonClientType get_ClientType() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_IpAddress() { }

	[CompilerGenerated]
	[IsReadOnly]
	public AntiCheatCommonClientSystemConfig get_RequiredSystemConfig() { }

	[CompilerGenerated]
	[IsReadOnly]
	public int get_Reserved02() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_UserId() { }

	[CompilerGenerated]
	public void set_AccountId_DEPRECATED(Utf8String value) { }

	[CompilerGenerated]
	public void set_ClientHandle(IntPtr value) { }

	[CompilerGenerated]
	public void set_ClientPlatform(AntiCheatCommonClientPlatform value) { }

	[CompilerGenerated]
	public void set_ClientType(AntiCheatCommonClientType value) { }

	[CompilerGenerated]
	public void set_IpAddress(Utf8String value) { }

	[CompilerGenerated]
	public void set_RequiredSystemConfig(AntiCheatCommonClientSystemConfig value) { }

	[CompilerGenerated]
	public void set_Reserved02(int value) { }

	[CompilerGenerated]
	public void set_UserId(ProductUserId value) { }

}

